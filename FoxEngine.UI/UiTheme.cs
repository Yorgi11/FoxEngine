namespace FoxEngine.UI;

public sealed record UiTheme
{
    public static UiTheme Default { get; } = new();

    public Color PanelBackground { get; init; } = new(0.08f, 0.09f, 0.11f, 0.94f);
    public Color PanelBorder { get; init; } = new(0.25f, 0.28f, 0.34f, 1.0f);
    public Color Text { get; init; } = new(0.92f, 0.94f, 0.98f, 1.0f);
    public Color MutedText { get; init; } = new(0.68f, 0.72f, 0.78f, 1.0f);
    public Color ButtonNormal { get; init; } = new(0.18f, 0.23f, 0.32f, 1.0f);
    public Color ButtonHovered { get; init; } = new(0.26f, 0.33f, 0.45f, 1.0f);
    public Color ButtonPressed { get; init; } = new(0.12f, 0.38f, 0.62f, 1.0f);
    public Color ButtonDisabled { get; init; } = new(0.12f, 0.13f, 0.16f, 1.0f);
    public Color Accent { get; init; } = new(0.18f, 0.52f, 0.86f, 1.0f);
    public float CornerRadius { get; init; } = 4.0f;
    public float Padding { get; init; } = 12.0f;
    public float Spacing { get; init; } = 8.0f;
    public float LineHeight { get; init; } = 20.0f;
}
