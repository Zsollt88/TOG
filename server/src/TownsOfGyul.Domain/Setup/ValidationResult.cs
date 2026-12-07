namespace TownsOfGyul.Domain.Setup;

// Every problem found, so a setup screen can show all of them at once.
public sealed class ValidationResult
{
    public static ValidationResult Valid { get; } = new ValidationResult(Array.Empty<string>());

    public ValidationResult(IReadOnlyList<string> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        Errors = errors.ToArray();
    }

    public IReadOnlyList<string> Errors { get; }

    public bool IsValid
    {
        get
        {
            return Errors.Count == 0;
        }
    }
}
