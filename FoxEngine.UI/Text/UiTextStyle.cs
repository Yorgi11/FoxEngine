using FoxEngine.Contracts.Graphics;

namespace FoxEngine.UI;

public readonly record struct UiTextStyle
{
    public required UiFontHandle Font { get; init; }
    public required float Size { get; init; }
    public required Color Color { get; init; }
    public int Weight { get; init; }
    public bool Italic { get; init; }
    public int Layer { get; init; }

    public static UiTextStyle Default => new()
    {
        Font = UiFontRegistry.Shared.DefaultFont,
        Size = 14.0f,
        Color = Color.White,
        Weight = 400
    };
}
