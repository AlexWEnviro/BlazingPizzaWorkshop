namespace BlazingPizza.Shared;

/// <summary>A single page of results from a sorted/filtered list query.</summary>
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();

    public int TotalCount { get; set; }
}
