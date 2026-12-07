namespace BlazingPizza.Application;

/// <summary>
/// Position use cases, independent of any UI or HTTP concerns.
/// </summary>
public interface IPositionService
{
	Task<Result<PagedResult<Position>>> GetPositionsAsync(PositionQuery query);

	Task<Result<Position>> GetPositionAsync(Guid positionId);

	Task<Result<Position>> CreatePositionAsync(Position position);

	Task<Result<Position>> UpdatePositionAsync(Position position);

	Task<List<PositionLookup>> GetPositionLookupAsync();
}
