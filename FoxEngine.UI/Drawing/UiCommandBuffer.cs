using FoxEngine.Contracts.Graphics;

namespace FoxEngine.UI;

internal sealed class UiCommandBuffer
{
    private readonly List<UiCommand> commands = [];

    public IReadOnlyList<UiCommand> Commands => commands;

    public void Clear() => commands.Clear();

    public void AddText(in UiTextDrawCommand command)
    {
        commands.Add(new UiCommand { Kind = UiCommandKind.Text, Text = command });
    }

    public void AddRectangle(in UiRectDrawCommand command)
    {
        commands.Add(new UiCommand { Kind = UiCommandKind.Rectangle, Rectangle = command });
    }

    public void AddCircle(in UiCircleDrawCommand command)
    {
        commands.Add(new UiCommand { Kind = UiCommandKind.Circle, Circle = command });
    }

    public void AddPolygon(in UiPolygonDrawCommand command)
    {
        commands.Add(new UiCommand { Kind = UiCommandKind.Polygon, Polygon = command });
    }

    public void AddTexture(in UiTextureDrawCommand command)
    {
        commands.Add(new UiCommand { Kind = UiCommandKind.Texture, Texture = command });
    }

    public void AddPushClip(Rect clip)
    {
        commands.Add(new UiCommand { Kind = UiCommandKind.PushClip, Clip = clip });
    }

    public void AddPopClip()
    {
        commands.Add(new UiCommand { Kind = UiCommandKind.PopClip });
    }
}
