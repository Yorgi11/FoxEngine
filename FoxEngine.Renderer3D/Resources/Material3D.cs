namespace FoxEngine.Renderer3D;

internal sealed class Material3D
{
    public required ShaderHandle Shader { get; init; }
    public Color BaseColor { get; set; }
    public TextureHandle MainTexture { get; set; }
}
