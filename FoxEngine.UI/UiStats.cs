namespace FoxEngine.UI;

public readonly record struct UiStats
{
    public required int SubmittedCommands { get; init; }
    public required int TextCommands { get; init; }
    public required int ShapeCommands { get; init; }
    public required int ImageCommands { get; init; }
    public required int ButtonCount { get; init; }
    public required int ActiveClipDepth { get; init; }
    public bool HasHoveredWidget { get; init; }
    public bool HasActiveWidget { get; init; }
}
