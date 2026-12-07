namespace BlazingPizza.Shared;

/// <summary>Lightweight projection of a Position for use in dropdown lists.</summary>
public class PositionLookup
{
    public Guid PositionId { get; set; }

    public string PositionNumber { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;
}
