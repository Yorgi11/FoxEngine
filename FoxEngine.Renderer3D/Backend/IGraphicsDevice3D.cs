namespace FoxEngine.Renderer3D;

internal interface IGraphicsDevice3D : IDisposable
{
    int Width { get; }
    int Height { get; }
    void Resize(int width, int height);
    void BeginFrame(Color clearColor, bool clearTarget, bool clearDepth);
    void DrawTriangle(in RasterVertex3D a, in RasterVertex3D b, in RasterVertex3D c, Color baseColor, Texture3DResource? texture);
    void EndFrame();
    void Present();
}

internal readonly record struct RasterVertex3D
{
    public required Vec3 Screen { get; init; }
    public required Vec2 TexCoord { get; init; }
    public required Color Color { get; init; }
    public required float Light { get; init; }
}
