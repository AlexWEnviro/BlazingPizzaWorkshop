using BlazingPizza.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlazingPizza;

[Route("api/positions")]
[ApiController]
[Authorize]
public class PositionsController : Controller
{
    private readonly IPositionService _positions;

    public PositionsController(IPositionService positions)
    {
        _positions = positions;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<Position>>> GetPositions([FromQuery] PositionQuery query)
        => ToActionResult(await _positions.GetPositionsAsync(query));

    [HttpGet("lookup")]
    public async Task<ActionResult<List<PositionLookup>>> GetPositionLookup()
        => Ok(await _positions.GetPositionLookupAsync());

    [HttpGet("{positionId:guid}")]
    public async Task<ActionResult<Position>> GetPosition(Guid positionId)
        => ToActionResult(await _positions.GetPositionAsync(positionId));

    [HttpPost]
    public async Task<ActionResult<Position>> CreatePosition(Position position)
        => ToActionResult(await _positions.CreatePositionAsync(position));

    [HttpPut("{positionId:guid}")]
    public async Task<ActionResult<Position>> UpdatePosition(Guid positionId, Position position)
    {
        position.PositionId = positionId;
        return ToActionResult(await _positions.UpdatePositionAsync(position));
    }

    private ActionResult<T> ToActionResult<T>(Result<T> result) => result.Status switch
    {
        ResultStatus.Ok => new ActionResult<T>(result.Value!),
        ResultStatus.NotFound => NotFound(),
        ResultStatus.Unauthorized => Unauthorized(),
        _ => BadRequest(result.Errors),
    };
}
