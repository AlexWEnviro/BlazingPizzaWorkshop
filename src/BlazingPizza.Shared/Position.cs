using System.ComponentModel.DataAnnotations;

namespace BlazingPizza.Shared;

/// <summary>
/// A role in the org chart that a <see cref="Worker"/> can be assigned to fill.
/// </summary>
public class Position
{
    public Guid PositionId { get; set; }

    [Required, MaxLength(15)]
    public string PositionNumber { get; set; } = string.Empty;

    [MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    /// <summary>The Position that manages this Position. Null for the top of the org chart (e.g. the CEO).</summary>
    public Guid? ReportsToId { get; set; }

    public Position? ReportsTo { get; set; }

    public PositionStatus Status { get; set; } = PositionStatus.Draft;

    [MaxLength(100)]
    public string? PurchaseOrder { get; set; }

    [MaxLength(15)]
    public string? PayrollId { get; set; }

    /// <summary>The Worker currently assigned to fill this Position.</summary>
    public Guid? WorkerId { get; set; }

    public Worker? Worker { get; set; }
}
