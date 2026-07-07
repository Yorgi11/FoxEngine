using FoxEngine.Contracts.Capabilities;
using FoxEngine.Types;

namespace FoxEngine.Contracts.Graphics;

public interface IRenderer2D : IEngineCapability
{
    ImageHandle CreateImage(
        int width,
        int height,
        ReadOnlySpan<byte> rgbaPixels);

    SpriteHandle CreateSprite(
        ImageHandle image,
        Rect sourceRect,
        Vec2 pivot,
        float pixelsPerUnit = 1.0f);

    PolygonHandle CreatePolygon(IReadOnlyList<Vec2> points);

    PolygonHandle CreatePolygon(RenderPolygon2D polygon);

    Camera2D CreateCamera(Vec2 position, Vec2 viewSize, float zoom = 1.0f);

    void SetCamera(Camera2D camera);

    void Begin(in Render2DBeginInfo beginInfo);

    void DrawImage(
        ImageHandle image,
        in Transform2D transform,
        in DrawImageOptions options);

    void DrawSprite(
        SpriteHandle sprite,
        in Transform2D transform,
        in DrawSpriteOptions options);

    void DrawPolygon(
        PolygonHandle polygon,
        in Transform2D transform,
        in DrawPolygonOptions options);

    void DrawPolygon(
        RenderPolygon2D polygon,
        in Transform2D transform,
        in DrawPolygonOptions options);

    void DrawLine(
        Vec2 start,
        Vec2 end,
        in DrawLineOptions options);

    void DrawText(
        string text,
        Vec2 position,
        in DrawTextOptions options);

    void PushClip(Rect clip);

    void PopClip();

    void End();

    Renderer2DStats GetStats();
}
