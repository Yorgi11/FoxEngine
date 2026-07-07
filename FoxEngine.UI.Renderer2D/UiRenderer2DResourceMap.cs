using FoxEngine.Contracts.Graphics;

namespace FoxEngine.UI.Renderer2D;

public sealed class UiRenderer2DResourceMap
{
    public RenderPolygon2D Rectangle { get; } = RenderPolygon2D.Rect(Vec2.One);
}
