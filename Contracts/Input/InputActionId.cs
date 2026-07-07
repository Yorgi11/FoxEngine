namespace FoxEngine.Contracts.Input;

public readonly record struct InputActionId
{
    public string Value { get; }

    public InputActionId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Input action id cannot be empty.", nameof(value));

        Value = value;
    }

    public override string ToString() => Value;
}
