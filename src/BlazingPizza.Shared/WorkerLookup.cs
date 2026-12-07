namespace BlazingPizza.Shared;

/// <summary>Lightweight projection of a Worker for use in dropdown lists.</summary>
public class WorkerLookup
{
    public Guid WorkerId { get; set; }

    public string FullName { get; set; } = string.Empty;
}
