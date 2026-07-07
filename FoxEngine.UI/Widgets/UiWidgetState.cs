namespace FoxEngine.UI;

public sealed class UiWidgetState
{
    public UiWidgetId HoveredWidget { get; set; }
    public UiWidgetId ActiveWidget { get; set; }
    public UiWidgetId FocusedWidget { get; set; }
    public UiWidgetId LastClickedWidget { get; set; }
}
