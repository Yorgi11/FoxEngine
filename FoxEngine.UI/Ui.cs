using FoxEngine.Contracts.Graphics;

namespace FoxEngine.UI;

public static class Ui
{
    private static IUiSystem? current;

    public static UiStats Stats => Required.Stats;
    public static UiInputState Input => Required.Input;
    public static UiInteractionState LastInteraction => Required.LastInteraction;

    internal static void Bind(IUiSystem system)
    {
        current = system;
    }

    public static void Begin(in UiBeginInfo beginInfo) => Required.Begin(beginInfo);

    public static void End() => Required.End();

    public static void Text(string text, in Vec2 position, in UiTextStyle style) => Required.Text(text, position, style);

    public static Vec2 WrappedText(string text, in Rect rect, in UiTextStyle style) => Required.WrappedText(text, rect, style);

    public static Vec2 RichText(string markup, in Rect rect, in UiTextStyle style) => Required.RichText(markup, rect, style);

    public static UiFont RegisterFontFamily(string familyName) => Required.RegisterFontFamily(familyName);

    public static UiFont LoadFontAsset(string path, string? familyName = null) => Required.LoadFontAsset(path, familyName);

    public static void Rectangle(in Rect rect, in Color color, float cornerRadius = 0.0f, int layer = 0)
        => Required.Rectangle(rect, color, cornerRadius, layer);

    public static void Circle(in Vec2 center, float radius, in Color color, int segments = 32, int layer = 0)
        => Required.Circle(center, radius, color, segments, layer);

    public static void Polygon(IReadOnlyList<Vec2> points, in Color color, int layer = 0)
        => Required.Polygon(points, color, layer);

    public static void Image(ImageHandle image, in Rect rect, in Color tint, int layer = 0)
        => Required.Image(image, rect, tint, layer);

    public static bool Button(string label, in Rect rect, bool enabled = true) => Required.Button(label, rect, enabled);

    public static void PushClip(in Rect clip) => Required.PushClip(clip);

    public static void PopClip() => Required.PopClip();

    public static void PushId(string id) => Required.PushId(id);

    public static void PopId() => Required.PopId();

    public static void BeginPanel(string title, in Rect rect) => Required.BeginPanel(title, rect);

    public static void EndPanel() => Required.EndPanel();

    public static void Label(string text) => Required.Label(text);

    public static bool Button(string label, bool enabled = true) => Required.Button(label, enabled);

    private static IUiSystem Required => current ?? throw new InvalidOperationException("Ui is not bound.");
}
