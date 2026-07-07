namespace FoxEngine.Contracts;

public readonly record struct CapabilityId
{
    public string Value { get; }

    public CapabilityId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Capability id cannot be empty.", nameof(value));

        Value = value;
    }

    public override string ToString() => Value;
}
