using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Graphics;
using FoxEngine.Contracts.Input;
using FoxEngine.Runtime;

namespace FoxEngine.UI;

public sealed class UiSystem : IUiSystem
{
    private readonly UiCommandBuffer commandBuffer = new();
    private readonly Stack<Rect> clipStack = new();
    private readonly Stack<PanelState> panels = new();
    private readonly UiWidgetIdStack idStack = new();
    private readonly UiWidgetState widgetState = new();
    private readonly UiFrameState frame = new();
    private IUiDrawBackend? backend;
    private IInputSystem? input;
    private bool isDrawing;

    public CapabilityId CapabilityId => Capabilities.Ui;
    public UiStats Stats { get; private set; }
    public UiInputState Input => frame.Input;
    public UiInteractionState LastInteraction { get; private set; }
    public UiTheme Theme { get; set; } = UiTheme.Default;

    public void BindBackend(IUiDrawBackend drawBackend)
    {
        backend = drawBackend ?? throw new ArgumentNullException(nameof(drawBackend));
    }

    public void BindInput(IInputSystem inputSystem)
    {
        input = inputSystem;
    }

    public void Begin(in UiBeginInfo beginInfo)
    {
        if (isDrawing)
            throw new InvalidOperationException("Ui.Begin was called while a UI frame is already active.");

        if (backend is null)
            throw new EngineException("UiSystem has no draw backend.");

        commandBuffer.Clear();
        clipStack.Clear();
        panels.Clear();
        idStack.Clear();
        frame.BeginInfo = beginInfo;
        frame.Input = UiInputState.FromInput(input);
        frame.TextCommands = 0;
        frame.ShapeCommands = 0;
        frame.ImageCommands = 0;
        frame.ButtonCount = 0;
        frame.CallOrder = 0;
        LastInteraction = default;
        widgetState.HoveredWidget = default;
        isDrawing = true;

        backend.BeginUi(new UiDrawBeginInfo
        {
            ViewSize = beginInfo.ViewSize,
            DpiScale = beginInfo.DpiScale
        });
    }

    public void End()
    {
        UiGuard.RequireDrawing(isDrawing);
        if (backend is null)
            throw new EngineException("UiSystem has no draw backend.");

        while (panels.Count > 0)
            EndPanel();

        Flush(backend);
        backend.EndUi();

        Stats = new UiStats
        {
            SubmittedCommands = commandBuffer.Commands.Count,
            TextCommands = frame.TextCommands,
            ShapeCommands = frame.ShapeCommands,
            ImageCommands = frame.ImageCommands,
            ButtonCount = frame.ButtonCount,
            ActiveClipDepth = clipStack.Count,
            HasHoveredWidget = widgetState.HoveredWidget.IsValid,
            HasActiveWidget = widgetState.ActiveWidget.IsValid
        };

        commandBuffer.Clear();
        clipStack.Clear();
        isDrawing = false;
    }

    public void Text(string text, in Vec2 position, in UiTextStyle style)
    {
        UiGuard.RequireDrawing(isDrawing);
        commandBuffer.AddText(new UiTextDrawCommand
        {
            Text = text,
            Font = style.Font,
            Position = position,
            Size = style.Size,
            Color = style.Color,
            Weight = style.Weight <= 0 ? 400 : style.Weight,
            Italic = style.Italic,
            Layer = style.Layer
        });
        frame.TextCommands++;
    }

    public Vec2 WrappedText(string text, in Rect rect, in UiTextStyle style)
    {
        UiGuard.RequireDrawing(isDrawing);
        UiTextLayout layout = UiTextMeasurement.Layout(
            [new UiRichTextRun { Text = text, Style = NormalizeTextStyle(style) }],
            rect.Width);
        DrawTextLayout(layout, rect.Position);
        return layout.Size;
    }

    public Vec2 RichText(string markup, in Rect rect, in UiTextStyle style)
    {
        UiGuard.RequireDrawing(isDrawing);
        IReadOnlyList<UiRichTextRun> runs = UiRichTextParser.Parse(markup, NormalizeTextStyle(style));
        UiTextLayout layout = UiTextMeasurement.Layout(runs, rect.Width);
        DrawTextLayout(layout, rect.Position);
        return layout.Size;
    }

    public UiFont RegisterFontFamily(string familyName)
    {
        return UiFontRegistry.Shared.RegisterFamily(familyName);
    }

    public UiFont LoadFontAsset(string path, string? familyName = null)
    {
        return UiFontRegistry.Shared.LoadFontAsset(path, familyName);
    }

    public void Rectangle(in Rect rect, in Color color, float cornerRadius = 0.0f, int layer = 0)
    {
        UiGuard.RequireDrawing(isDrawing);
        commandBuffer.AddRectangle(new UiRectDrawCommand
        {
            Rect = rect,
            Color = color,
            CornerRadius = cornerRadius,
            Layer = layer
        });
        frame.ShapeCommands++;
    }

    public void Circle(in Vec2 center, float radius, in Color color, int segments = 32, int layer = 0)
    {
        UiGuard.RequireDrawing(isDrawing);
        commandBuffer.AddCircle(new UiCircleDrawCommand
        {
            Center = center,
            Radius = radius,
            Color = color,
            Segments = System.Math.Max(8, segments),
            Layer = layer
        });
        frame.ShapeCommands++;
    }

    public void Polygon(IReadOnlyList<Vec2> points, in Color color, int layer = 0)
    {
        UiGuard.RequireDrawing(isDrawing);
        commandBuffer.AddPolygon(new UiPolygonDrawCommand
        {
            Points = points.ToArray(),
            Color = color,
            Layer = layer
        });
        frame.ShapeCommands++;
    }

    public void Image(ImageHandle image, in Rect rect, in Color tint, int layer = 0)
    {
        UiGuard.RequireDrawing(isDrawing);
        commandBuffer.AddTexture(new UiTextureDrawCommand
        {
            Image = image,
            Rect = rect,
            Tint = tint,
            Layer = layer
        });
        frame.ImageCommands++;
    }

    public bool Button(string label, in Rect rect, bool enabled = true)
    {
        UiGuard.RequireDrawing(isDrawing);
        frame.ButtonCount++;

        UiWidgetId id = BuildWidgetId("button", label);
        UiInteractionState interaction = EvaluateInteraction(id, rect, enabled);
        LastInteraction = interaction;

        Color color = interaction.Disabled
            ? Theme.ButtonDisabled
            : interaction.Held || interaction.Pressed
                ? Theme.ButtonPressed
                : interaction.Hovered
                    ? Theme.ButtonHovered
                    : Theme.ButtonNormal;

        Rectangle(rect, color, Theme.CornerRadius, 10);
        Vec2 textSize = UiTextMeasurement.Measure(label, 14.0f);
        Vec2 textPosition = rect.Center - (textSize * 0.5f);
        Text(label, textPosition, new UiTextStyle
        {
            Font = UiFontRegistry.Shared.DefaultFont,
            Size = 14.0f,
            Color = enabled ? Theme.Text : Theme.MutedText,
            Weight = 400,
            Layer = 11
        });

        if (interaction.Clicked)
            widgetState.LastClickedWidget = id;

        return interaction.Clicked;
    }

    public void PushClip(in Rect clip)
    {
        UiGuard.RequireDrawing(isDrawing);
        Rect resolved = clipStack.Count > 0 ? clipStack.Peek().Intersection(clip) : clip;
        clipStack.Push(resolved);
        commandBuffer.AddPushClip(resolved);
    }

    public void PopClip()
    {
        UiGuard.RequireDrawing(isDrawing);
        if (clipStack.Count == 0)
            throw new InvalidOperationException("Ui.PopClip was called with an empty clip stack.");

        clipStack.Pop();
        commandBuffer.AddPopClip();
    }

    public void PushId(string id)
    {
        UiGuard.RequireDrawing(isDrawing);
        idStack.Push(id);
    }

    public void PopId()
    {
        UiGuard.RequireDrawing(isDrawing);
        idStack.Pop();
    }

    public void BeginPanel(string title, in Rect rect)
    {
        UiGuard.RequireDrawing(isDrawing);
        PushId(title);
        Rectangle(rect, Theme.PanelBackground, Theme.CornerRadius, 0);
        Rectangle(new Rect(rect.X, rect.Y, rect.Width, 1.0f), Theme.PanelBorder, 0.0f, 1);
        PushClip(rect);

        float pad = Theme.Padding;
        Rect content = new(
            rect.X + pad,
            rect.Y + pad,
            System.Math.Max(1.0f, rect.Width - (pad * 2.0f)),
            System.Math.Max(1.0f, rect.Height - (pad * 2.0f)));
        panels.Push(new PanelState
        {
            Bounds = rect,
            Layout = new UiLayoutContext
            {
                ContentRect = content,
                Cursor = content.Position,
                Direction = UiLayoutDirection.Vertical,
                Spacing = Theme.Spacing
            }
        });
    }

    public void EndPanel()
    {
        UiGuard.RequireDrawing(isDrawing);
        if (panels.Count == 0)
            throw new InvalidOperationException("Ui.EndPanel was called without a matching Ui.BeginPanel.");

        panels.Pop();
        PopClip();
        PopId();
    }

    public void Label(string text)
    {
        UiGuard.RequireDrawing(isDrawing);
        UiLayoutContext layout = CurrentLayout();
        Rect rect = layout.Next(layout.ContentRect.Width, Theme.LineHeight);
        Text(text, rect.Position, new UiTextStyle
        {
            Font = UiFontRegistry.Shared.DefaultFont,
            Size = 14.0f,
            Color = Theme.Text,
            Weight = 400,
            Layer = 20
        });
    }

    public bool Button(string label, bool enabled = true)
    {
        UiGuard.RequireDrawing(isDrawing);
        UiLayoutContext layout = CurrentLayout();
        Rect rect = layout.Next(System.Math.Min(180.0f, layout.ContentRect.Width), 32.0f);
        return Button(label, rect, enabled);
    }

    private UiInteractionState EvaluateInteraction(UiWidgetId id, Rect rect, bool enabled)
    {
        if (!enabled)
        {
            if (widgetState.ActiveWidget == id && frame.Input.LeftReleased)
                widgetState.ActiveWidget = default;

            return new UiInteractionState
            {
                Hovered = false,
                Pressed = false,
                Held = false,
                Released = false,
                Clicked = false,
                Disabled = true
            };
        }

        bool hovered = rect.Contains(frame.Input.MousePosition);
        if (hovered)
            widgetState.HoveredWidget = id;

        bool pressed = hovered && frame.Input.LeftPressed;
        if (pressed)
            widgetState.ActiveWidget = id;

        bool active = widgetState.ActiveWidget == id;
        bool held = active && frame.Input.LeftHeld;
        bool released = active && frame.Input.LeftReleased;
        bool clicked = released && hovered;

        if (released)
            widgetState.ActiveWidget = default;

        return new UiInteractionState
        {
            Hovered = hovered,
            Pressed = pressed,
            Held = held,
            Released = released,
            Clicked = clicked,
            Disabled = false
        };
    }

    private UiWidgetId BuildWidgetId(string kind, string label)
    {
        ulong hash = idStack.CurrentScope;
        hash = UiHash.Combine(hash, kind);
        hash = UiHash.Combine(hash, label);
        hash = UiHash.Combine(hash, (ulong)frame.CallOrder++);
        return new UiWidgetId(hash);
    }

    private void DrawTextLayout(UiTextLayout layout, Vec2 origin)
    {
        foreach (UiTextLayoutRun run in layout.Runs)
            Text(run.Text, origin + run.Position, run.Style);
    }

    private static UiTextStyle NormalizeTextStyle(UiTextStyle style)
    {
        return style with
        {
            Font = style.Font.IsValid ? style.Font : UiFontRegistry.Shared.DefaultFont,
            Size = style.Size > 0.0f ? style.Size : 14.0f,
            Weight = style.Weight > 0 ? style.Weight : 400
        };
    }

    private UiLayoutContext CurrentLayout()
    {
        if (panels.Count == 0)
            throw new InvalidOperationException("Layout widgets require Ui.BeginPanel.");

        return panels.Peek().Layout;
    }

    private void Flush(IUiDrawBackend drawBackend)
    {
        foreach (UiCommand command in commandBuffer.Commands)
        {
            switch (command.Kind)
            {
                case UiCommandKind.Text:
                    drawBackend.DrawText(command.Text);
                    break;
                case UiCommandKind.Rectangle:
                    drawBackend.DrawRectangle(command.Rectangle);
                    break;
                case UiCommandKind.Circle:
                    drawBackend.DrawCircle(command.Circle);
                    break;
                case UiCommandKind.Polygon:
                    drawBackend.DrawPolygon(command.Polygon);
                    break;
                case UiCommandKind.Texture:
                    drawBackend.DrawTexture(command.Texture);
                    break;
                case UiCommandKind.PushClip:
                    drawBackend.PushClip(command.Clip);
                    break;
                case UiCommandKind.PopClip:
                    drawBackend.PopClip();
                    break;
            }
        }
    }
}
