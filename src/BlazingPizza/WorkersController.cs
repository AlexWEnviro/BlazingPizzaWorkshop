using BlazingPizza.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlazingPizza;

[Route("api/workers")]
[ApiController]
[Authorize]
public class WorkersController : Controller
{
    private readonly IWorkerService _workers;

    public WorkersController(IWorkerService workers)
    {
        _workers = workers;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<Worker>>> GetWorkers([FromQuery] WorkerQuery query)
        => ToActionResult(await _workers.GetWorkersAsync(query));

    [HttpGet("lookup")]
    public async Task<ActionResult<List<WorkerLookup>>> GetWorkerLookup()
        => Ok(await _workers.GetWorkerLookupAsync());

    [HttpGet("{workerId:guid}")]
    public async Task<ActionResult<Worker>> GetWorker(Guid workerId)
        => ToActionResult(await _workers.GetWorkerAsync(workerId));

    [HttpPost]
    public async Task<ActionResult<Worker>> CreateWorker(Worker worker)
        => ToActionResult(await _workers.CreateWorkerAsync(worker));

    [HttpPut("{workerId:guid}")]
    public async Task<ActionResult<Worker>> UpdateWorker(Guid workerId, Worker worker)
    {
        worker.WorkerId = workerId;
        return ToActionResult(await _workers.UpdateWorkerAsync(worker));
    }

    private ActionResult<T> ToActionResult<T>(Result<T> result) => result.Status switch
    {
        ResultStatus.Ok => new ActionResult<T>(result.Value!),
        ResultStatus.NotFound => NotFound(),
        ResultStatus.Unauthorized => Unauthorized(),
        _ => BadRequest(result.Errors),
    };
}
