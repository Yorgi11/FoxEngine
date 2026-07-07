namespace FoxEngine.Runtime;

public sealed record EngineBuildOptions
{
    public string[] Args { get; init; } = Array.Empty<string>();
    public bool IsHeadless { get; init; }
    public bool ValidateModulesOnBuild { get; init; } = true;
    public bool ThrowOnValidationFailure { get; init; } = true;
    public float FixedDeltaSeconds { get; init; } = 1.0f / 60.0f;
    public int MaxFixedStepsPerFrame { get; init; } = 5;

    public void Validate()
    {
        if (FixedDeltaSeconds <= 0.0f)
            throw new ArgumentOutOfRangeException(nameof(FixedDeltaSeconds), "Fixed delta seconds must be greater than zero.");

        if (MaxFixedStepsPerFrame <= 0)
            throw new ArgumentOutOfRangeException(nameof(MaxFixedStepsPerFrame), "Max fixed steps per frame must be greater than zero.");
    }
}
