namespace FoxEngine.UI;

public readonly record struct UiLayoutOptions
{
    public UiLayoutDirection Direction { get; init; }
    public UiPadding Padding { get; init; }
    public float Spacing { get; init; }
}
