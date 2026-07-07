using FoxEngine.Contracts.Capabilities;
using FoxEngine.Types;

namespace FoxEngine.Contracts.Graphics;

public interface IUiDrawBackend : IEngineCapability
{
    void BeginUi(in UiDrawBeginInfo beginInfo);

    void DrawText(in UiTextDrawCommand command);

    void DrawRectangle(in UiRectDrawCommand command);

    void DrawCircle(in UiCircleDrawCommand command);

    void DrawPolygon(in UiPolygonDrawCommand command);

    void DrawTexture(in UiTextureDrawCommand command);

    void PushClip(Rect clip);

    void PopClip();

    void EndUi();
}
