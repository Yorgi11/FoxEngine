using FoxEngine.Contracts.Diagnostics;

namespace FoxEngine.Runtime;

public sealed class RuntimeValidationException : Exception
{
    public ValidationResult ValidationResult { get; }

    public RuntimeValidationException(ValidationResult validationResult)
        : base(BuildMessage(validationResult))
    {
        ValidationResult = validationResult;
    }

    private static string BuildMessage(ValidationResult validationResult)
    {
        string errors = string.Join(Environment.NewLine, validationResult.Errors.Select(e => $"{e.Code}: {e.Message}"));
        return $"Runtime validation failed.{Environment.NewLine}{errors}";
    }
}
