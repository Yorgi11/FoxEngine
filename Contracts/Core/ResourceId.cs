namespace FoxEngine.Contracts;

public readonly record struct ResourceId
{
    public string Value { get; }

    public ResourceId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Resource id cannot be empty.", nameof(value));

        Value = value;
    }

    public override string ToString() => Value;
}
