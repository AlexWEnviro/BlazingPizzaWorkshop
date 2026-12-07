using System.ComponentModel.DataAnnotations;

namespace BlazingPizza.Shared;

/// <summary>
/// A person who can be assigned to fill a <see cref="Position"/>.
/// </summary>
public class Worker
{
    public Guid WorkerId { get; set; }

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? MiddleName { get; set; }

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string KnownAs { get; set; } = string.Empty;

    /// <summary>FK reference to the user's record in Entra ID.</summary>
    public Guid? EntraId { get; set; }

    [Required, MaxLength(150), EmailAddress]
    public string EmailAddress { get; set; } = string.Empty;

    public WorkerStatus Status { get; set; } = WorkerStatus.Applicant;

    public string FullName => string.IsNullOrWhiteSpace(MiddleName)
        ? $"{FirstName} {LastName}"
        : $"{FirstName} {MiddleName} {LastName}";
}
