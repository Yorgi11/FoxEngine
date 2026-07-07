using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Graphics;
using FoxEngine.Types;

namespace FoxEngine.UI;

public interface IUiSystem : IEngineCapability
{
    UiStats Stats { get; }
    UiInputState Input { get; }
    UiInteractionState LastInteraction { get; }

    void Begin(in UiBeginInfo beginInfo);

    void End();

    void Text(string text, in Vec2 position, in UiTextStyle style);

    Vec2 WrappedText(string text, in Rect rect, in UiTextStyle style);

    Vec2 RichText(string markup, in Rect rect, in UiTextStyle style);

    UiFont RegisterFontFamily(string familyName);

    UiFont LoadFontAsset(string path, string? familyName = null);

    void Rectangle(in Rect rect, in Color color, float cornerRadius = 0.0f, int layer = 0);

    void Circle(in Vec2 center, float radius, in Color color, int segments = 32, int layer = 0);

    void Polygon(IReadOnlyList<Vec2> points, in Color color, int layer = 0);

    void Image(ImageHandle image, in Rect rect, in Color tint, int layer = 0);

    bool Button(string label, in Rect rect, bool enabled = true);

    void PushClip(in Rect clip);

    void PopClip();

    void PushId(string id);

    void PopId();

    void BeginPanel(string title, in Rect rect);

    void EndPanel();

    void Label(string text);

    bool Button(string label, bool enabled = true);
}
