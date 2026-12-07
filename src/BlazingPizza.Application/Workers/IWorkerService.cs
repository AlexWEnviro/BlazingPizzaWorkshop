namespace BlazingPizza.Application;

/// <summary>
/// Worker use cases, independent of any UI or HTTP concerns.
/// </summary>
public interface IWorkerService
{
	Task<Result<PagedResult<Worker>>> GetWorkersAsync(WorkerQuery query);

	Task<Result<Worker>> GetWorkerAsync(Guid workerId);

	Task<Result<Worker>> CreateWorkerAsync(Worker worker);

	Task<Result<Worker>> UpdateWorkerAsync(Worker worker);

	Task<List<WorkerLookup>> GetWorkerLookupAsync();
}
