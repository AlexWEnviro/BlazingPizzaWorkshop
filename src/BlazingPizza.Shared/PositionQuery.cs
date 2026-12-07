namespace BlazingPizza.Shared;

/// <summary>Paging, sorting and filtering options for listing Positions.</summary>
public class PositionQuery
{
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    /// <summary>Property name to sort by, e.g. "Title". Defaults to "PositionNumber".</summary>
    public string? SortBy { get; set; }

    public bool SortDescending { get; set; }

    public string? PositionNumber { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? PurchaseOrder { get; set; }

    public string? PayrollId { get; set; }

    public PositionStatus? Status { get; set; }
}
