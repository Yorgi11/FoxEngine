namespace FoxEngine.UI;

public readonly record struct ButtonResult
{
    public required bool Clicked { get; init; }
    public required UiInteractionState Interaction { get; init; }
}
