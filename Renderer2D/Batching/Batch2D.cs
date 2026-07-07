namespace FoxEngine.Renderer2D;

internal sealed record Batch2D
{
    public required IReadOnlyList<RenderCommand2D> Commands { get; init; }
    public Rect? Clip { get; init; }
    public uint TextureId { get; init; }
}
