namespace FoxEngine.Renderer3D;

internal sealed class Texture3DResource
{
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required byte[] Rgba { get; init; }
}
