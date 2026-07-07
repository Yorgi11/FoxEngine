namespace FoxEngine.UI;

public readonly record struct UiInteractionState
{
    public required bool Hovered { get; init; }
    public required bool Pressed { get; init; }
    public required bool Held { get; init; }
    public required bool Released { get; init; }
    public required bool Clicked { get; init; }
    public required bool Disabled { get; init; }
}
