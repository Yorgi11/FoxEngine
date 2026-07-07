namespace FoxEngine.UI.Renderer2D;

internal static class UiRenderer2DConversion
{
    public static Transform2D RectTransform(Rect rect) => new(rect.Center, 0.0f, rect.Size);
}
