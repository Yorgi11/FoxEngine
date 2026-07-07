namespace FoxEngine.Contracts.Graphics;

public readonly record struct Renderer2DStats
{
    public required int SubmittedImages { get; init; }
    public required int SubmittedSprites { get; init; }
    public required int SubmittedPolygons { get; init; }
    public int SubmittedLines { get; init; }
    public int SubmittedText { get; init; }
    public required int DrawCalls { get; init; }
    public required int Batches { get; init; }
}
