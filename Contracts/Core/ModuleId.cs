namespace FoxEngine.Contracts;

public readonly record struct ModuleId
{
    public string Value { get; }

    public ModuleId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Module id cannot be empty.", nameof(value));

        Value = value;
    }

    public override string ToString() => Value;
}
