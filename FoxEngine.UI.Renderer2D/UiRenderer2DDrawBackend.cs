using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Graphics;
using FoxEngine.Runtime;

namespace FoxEngine.UI.Renderer2D;

public sealed class UiRenderer2DDrawBackend : IUiDrawBackend
{
    private readonly UiRenderer2DResourceMap resources = new();
    private IRenderer2D? renderer;
    private UiDrawBeginInfo beginInfo;

    public CapabilityId CapabilityId => Capabilities.UiDrawBackend;

    public void BindRenderer(IRenderer2D renderer)
    {
        this.renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
    }

    public void BeginUi(in UiDrawBeginInfo beginInfo)
    {
        this.beginInfo = beginInfo;
    }

    public void DrawText(in UiTextDrawCommand command)
    {
        RequiredRenderer().DrawText(
            command.Text,
            command.Position,
            new DrawTextOptions
            {
                Color = command.Color,
                Size = command.Size,
                FontFamily = UiFontRegistry.Shared.Resolve(command.Font).FamilyName,
                Weight = command.Weight <= 0 ? 400 : command.Weight,
                Italic = command.Italic,
                Layer = command.Layer
            });
    }

    public void DrawRectangle(in UiRectDrawCommand command)
    {
        RequiredRenderer().DrawPolygon(
            resources.Rectangle,
            new Transform2D(command.Rect.Center, 0.0f, command.Rect.Size),
            new DrawPolygonOptions
            {
                FillColor = command.Color,
                OutlineColor = command.Color,
                OutlineThickness = 1.0f,
                FillMode = PolygonFillMode.Fill,
                Layer = command.Layer
            });
    }

    public void DrawCircle(in UiCircleDrawCommand command)
    {
        RequiredRenderer().DrawPolygon(
            RenderPolygon2D.Circle(command.Radius, command.Segments),
            new Transform2D(command.Center, 0.0f, Vec2.One),
            new DrawPolygonOptions
            {
                FillColor = command.Color,
                OutlineColor = command.Color,
                OutlineThickness = 1.0f,
                FillMode = PolygonFillMode.Fill,
                Layer = command.Layer
            });
    }

    public void DrawPolygon(in UiPolygonDrawCommand command)
    {
        RequiredRenderer().DrawPolygon(
            new RenderPolygon2D(command.Points),
            Transform2D.Identity,
            new DrawPolygonOptions
            {
                FillColor = command.Color,
                OutlineColor = command.Color,
                OutlineThickness = 1.0f,
                FillMode = PolygonFillMode.Fill,
                Layer = command.Layer
            });
    }

    public void DrawTexture(in UiTextureDrawCommand command)
    {
        RequiredRenderer().DrawImage(
            command.Image,
            new Transform2D(command.Rect.Center, 0.0f, command.Rect.Size),
            new DrawImageOptions
            {
                Tint = command.Tint,
                Layer = command.Layer
            });
    }

    public void PushClip(Rect clip)
    {
        RequiredRenderer().PushClip(clip);
    }

    public void PopClip()
    {
        RequiredRenderer().PopClip();
    }

    public void EndUi()
    {
    }

    private IRenderer2D RequiredRenderer()
    {
        return renderer ?? throw new EngineException("UiRenderer2DDrawBackend has no Renderer2D capability.");
    }
}
