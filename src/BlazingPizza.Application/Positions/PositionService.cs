using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace BlazingPizza.Application;

public class PositionService : IPositionService
{
	private readonly PizzaStoreContext _db;

	public PositionService(PizzaStoreContext db)
	{
		_db = db;
	}

	public async Task<Result<PagedResult<Position>>> GetPositionsAsync(PositionQuery query)
	{
		var positions = PositionsWithDetails();

		if (!string.IsNullOrWhiteSpace(query.PositionNumber))
			positions = positions.Where(p => p.PositionNumber.Contains(query.PositionNumber));

		if (!string.IsNullOrWhiteSpace(query.Title))
			positions = positions.Where(p => p.Title.Contains(query.Title));

		if (!string.IsNullOrWhiteSpace(query.Description))
			positions = positions.Where(p => p.Description.Contains(query.Description));

		if (!string.IsNullOrWhiteSpace(query.PurchaseOrder))
			positions = positions.Where(p => p.PurchaseOrder != null && p.PurchaseOrder.Contains(query.PurchaseOrder));

		if (!string.IsNullOrWhiteSpace(query.PayrollId))
			positions = positions.Where(p => p.PayrollId != null && p.PayrollId.Contains(query.PayrollId));

		if (query.Status.HasValue)
			positions = positions.Where(p => p.Status == query.Status.Value);

		positions = ApplySort(positions, query.SortBy, query.SortDescending);

		var totalCount = await positions.CountAsync();

		var pageSize = query.PageSize <= 0 ? 10 : query.PageSize;
		var page = query.Page <= 0 ? 1 : query.Page;

		var items = await positions
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync();

		return Result<PagedResult<Position>>.Ok(new PagedResult<Position> { Items = items, TotalCount = totalCount });
	}

	public async Task<Result<Position>> GetPositionAsync(Guid positionId)
	{
		var position = await PositionsWithDetails().SingleOrDefaultAsync(p => p.PositionId == positionId);

		return position is null
			? Result<Position>.NotFound($"Position {positionId} was not found.")
			: Result<Position>.Ok(position);
	}

	public async Task<Result<Position>> CreatePositionAsync(Position position)
	{
		var errors = await Validate(position);
		if (errors.Count > 0)
		{
			return Result<Position>.Invalid(errors);
		}

		position.PositionId = Guid.NewGuid();

		_db.Positions.Add(position);
		await _db.SaveChangesAsync();

		return await GetPositionAsync(position.PositionId);
	}

	public async Task<Result<Position>> UpdatePositionAsync(Position position)
	{
		var errors = await Validate(position);
		if (errors.Count > 0)
		{
			return Result<Position>.Invalid(errors);
		}

		var existing = await _db.Positions.SingleOrDefaultAsync(p => p.PositionId == position.PositionId);
		if (existing is null)
		{
			return Result<Position>.NotFound($"Position {position.PositionId} was not found.");
		}

		existing.PositionNumber = position.PositionNumber;
		existing.Description = position.Description;
		existing.Title = position.Title;
		existing.ReportsToId = position.ReportsToId;
		existing.Status = position.Status;
		existing.PurchaseOrder = position.PurchaseOrder;
		existing.PayrollId = position.PayrollId;
		existing.WorkerId = position.WorkerId;

		await _db.SaveChangesAsync();

		return await GetPositionAsync(existing.PositionId);
	}

	public async Task<List<PositionLookup>> GetPositionLookupAsync()
	{
		var positions = await _db.Positions
			.OrderBy(p => p.PositionNumber)
			.ToListAsync();

		return positions
			.Select(p => new PositionLookup { PositionId = p.PositionId, PositionNumber = p.PositionNumber, Title = p.Title })
			.ToList();
	}

	private IQueryable<Position> PositionsWithDetails() => _db.Positions
		.Include(p => p.ReportsTo)
		.Include(p => p.Worker);

	private static IQueryable<Position> ApplySort(IQueryable<Position> positions, string? sortBy, bool descending) => sortBy switch
	{
		"Title" => descending ? positions.OrderByDescending(p => p.Title) : positions.OrderBy(p => p.Title),
		"Description" => descending ? positions.OrderByDescending(p => p.Description) : positions.OrderBy(p => p.Description),
		"Status" => descending ? positions.OrderByDescending(p => p.Status) : positions.OrderBy(p => p.Status),
		"PurchaseOrder" => descending ? positions.OrderByDescending(p => p.PurchaseOrder) : positions.OrderBy(p => p.PurchaseOrder),
		"PayrollId" => descending ? positions.OrderByDescending(p => p.PayrollId) : positions.OrderBy(p => p.PayrollId),
		_ => descending ? positions.OrderByDescending(p => p.PositionNumber) : positions.OrderBy(p => p.PositionNumber),
	};

	private async Task<List<string>> Validate(Position position)
	{
		var results = new List<ValidationResult>();
		Validator.TryValidateObject(position, new ValidationContext(position), results, validateAllProperties: true);
		var errors = results.Select(r => r.ErrorMessage ?? "Invalid position.").ToList();

		if (position.ReportsToId.HasValue)
		{
			if (position.ReportsToId.Value == position.PositionId)
			{
				errors.Add("A position cannot report to itself.");
			}
			else if (!await _db.Positions.AnyAsync(p => p.PositionId == position.ReportsToId.Value))
			{
				errors.Add("The selected manager position does not exist.");
			}
		}

		if (position.WorkerId.HasValue && !await _db.Workers.AnyAsync(w => w.WorkerId == position.WorkerId.Value))
		{
			errors.Add("The selected worker does not exist.");
		}

		var duplicateNumber = await _db.Positions.AnyAsync(p =>
			p.PositionNumber == position.PositionNumber && p.PositionId != position.PositionId);
		if (duplicateNumber)
		{
			errors.Add($"Position number '{position.PositionNumber}' is already in use.");
		}

		return errors;
	}
}
