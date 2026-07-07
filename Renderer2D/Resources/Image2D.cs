namespace FoxEngine.Renderer2D;

internal sealed class Image2D
{
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required byte[] RgbaPixels { get; init; }
}
