namespace BlazingPizza.Shared;

/// <summary>Thrown by <see cref="IRepository"/> implementations when the server rejects a request as invalid.</summary>
public class ApiValidationException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public ApiValidationException(IReadOnlyList<string> errors)
        : base(string.Join(" ", errors))
    {
        Errors = errors;
    }
}
