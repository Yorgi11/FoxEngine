using FoxEngine.Contracts.Graphics;

namespace FoxEngine.UI;

internal enum UiCommandKind
{
    Text,
    Rectangle,
    Circle,
    Polygon,
    Texture,
    PushClip,
    PopClip
}

internal sealed record UiCommand
{
    public required UiCommandKind Kind { get; init; }
    public UiTextDrawCommand Text { get; init; }
    public UiRectDrawCommand Rectangle { get; init; }
    public UiCircleDrawCommand Circle { get; init; }
    public UiPolygonDrawCommand Polygon { get; init; }
    public UiTextureDrawCommand Texture { get; init; }
    public Rect Clip { get; init; }
}
