using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace BlazingPizza.Application;

public class WorkerService : IWorkerService
{
	private readonly PizzaStoreContext _db;

	public WorkerService(PizzaStoreContext db)
	{
		_db = db;
	}

	public async Task<Result<PagedResult<Worker>>> GetWorkersAsync(WorkerQuery query)
	{
		var workers = _db.Workers.AsQueryable();

		if (!string.IsNullOrWhiteSpace(query.FirstName))
			workers = workers.Where(w => w.FirstName.Contains(query.FirstName));

		if (!string.IsNullOrWhiteSpace(query.LastName))
			workers = workers.Where(w => w.LastName.Contains(query.LastName));

		if (!string.IsNullOrWhiteSpace(query.KnownAs))
			workers = workers.Where(w => w.KnownAs.Contains(query.KnownAs));

		if (!string.IsNullOrWhiteSpace(query.EmailAddress))
			workers = workers.Where(w => w.EmailAddress.Contains(query.EmailAddress));

		if (query.Status.HasValue)
			workers = workers.Where(w => w.Status == query.Status.Value);

		workers = ApplySort(workers, query.SortBy, query.SortDescending);

		var totalCount = await workers.CountAsync();

		var pageSize = query.PageSize <= 0 ? 10 : query.PageSize;
		var page = query.Page <= 0 ? 1 : query.Page;

		var items = await workers
			.Skip((page - 1) * pageSize)
			.Take(pageSize)
			.ToListAsync();

		return Result<PagedResult<Worker>>.Ok(new PagedResult<Worker> { Items = items, TotalCount = totalCount });
	}

	public async Task<Result<Worker>> GetWorkerAsync(Guid workerId)
	{
		var worker = await _db.Workers.SingleOrDefaultAsync(w => w.WorkerId == workerId);

		return worker is null
			? Result<Worker>.NotFound($"Worker {workerId} was not found.")
			: Result<Worker>.Ok(worker);
	}

	public async Task<Result<Worker>> CreateWorkerAsync(Worker worker)
	{
		var errors = Validate(worker);
		if (errors.Count > 0)
		{
			return Result<Worker>.Invalid(errors);
		}

		worker.WorkerId = Guid.NewGuid();

		_db.Workers.Add(worker);
		await _db.SaveChangesAsync();

		return Result<Worker>.Ok(worker);
	}

	public async Task<Result<Worker>> UpdateWorkerAsync(Worker worker)
	{
		var errors = Validate(worker);
		if (errors.Count > 0)
		{
			return Result<Worker>.Invalid(errors);
		}

		var existing = await _db.Workers.SingleOrDefaultAsync(w => w.WorkerId == worker.WorkerId);
		if (existing is null)
		{
			return Result<Worker>.NotFound($"Worker {worker.WorkerId} was not found.");
		}

		existing.FirstName = worker.FirstName;
		existing.MiddleName = worker.MiddleName;
		existing.LastName = worker.LastName;
		existing.KnownAs = worker.KnownAs;
		existing.EntraId = worker.EntraId;
		existing.EmailAddress = worker.EmailAddress;
		existing.Status = worker.Status;

		await _db.SaveChangesAsync();

		return Result<Worker>.Ok(existing);
	}

	public async Task<List<WorkerLookup>> GetWorkerLookupAsync()
	{
		var workers = await _db.Workers
			.OrderBy(w => w.KnownAs)
			.ToListAsync();

		return workers
			.Select(w => new WorkerLookup { WorkerId = w.WorkerId, FullName = w.FullName })
			.ToList();
	}

	private static IQueryable<Worker> ApplySort(IQueryable<Worker> workers, string? sortBy, bool descending) => sortBy switch
	{
		"FirstName" => descending ? workers.OrderByDescending(w => w.FirstName) : workers.OrderBy(w => w.FirstName),
		"LastName" => descending ? workers.OrderByDescending(w => w.LastName) : workers.OrderBy(w => w.LastName),
		"EmailAddress" => descending ? workers.OrderByDescending(w => w.EmailAddress) : workers.OrderBy(w => w.EmailAddress),
		"Status" => descending ? workers.OrderByDescending(w => w.Status) : workers.OrderBy(w => w.Status),
		_ => descending ? workers.OrderByDescending(w => w.KnownAs) : workers.OrderBy(w => w.KnownAs),
	};

	private static List<string> Validate(Worker worker)
	{
		var results = new List<ValidationResult>();
		Validator.TryValidateObject(worker, new ValidationContext(worker), results, validateAllProperties: true);
		return results.Select(r => r.ErrorMessage ?? "Invalid worker.").ToList();
	}
}
