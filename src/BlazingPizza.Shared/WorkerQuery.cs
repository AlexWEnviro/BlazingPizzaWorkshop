namespace BlazingPizza.Shared;

/// <summary>Paging, sorting and filtering options for listing Workers.</summary>
public class WorkerQuery
{
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    /// <summary>Property name to sort by, e.g. "LastName". Defaults to "KnownAs".</summary>
    public string? SortBy { get; set; }

    public bool SortDescending { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? KnownAs { get; set; }

    public string? EmailAddress { get; set; }

    public WorkerStatus? Status { get; set; }
}
