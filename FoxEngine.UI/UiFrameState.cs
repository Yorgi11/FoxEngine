namespace FoxEngine.UI;

internal sealed class UiFrameState
{
    public UiBeginInfo BeginInfo { get; set; }
    public UiInputState Input { get; set; }
    public int TextCommands { get; set; }
    public int ShapeCommands { get; set; }
    public int ImageCommands { get; set; }
    public int ButtonCount { get; set; }
    public int CallOrder { get; set; }
}
