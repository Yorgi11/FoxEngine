using System.Diagnostics.CodeAnalysis;

namespace FoxEngine.Renderer3D;

internal sealed class Renderer3DResourceRegistry
{
    private readonly Dictionary<MeshHandle, Mesh3D> meshes = new();
    private readonly Dictionary<TextureHandle, Texture3DResource> textures = new();
    private readonly Dictionary<ShaderHandle, Shader3D> shaders = new();
    private readonly Dictionary<MaterialHandle, Material3D> materials = new();
    private uint nextMesh = 1;
    private uint nextTexture = 1;
    private uint nextShader = 1;
    private uint nextMaterial = 1;

    public MeshHandle CreateMesh(Mesh3D mesh) { MeshHandle h = new(nextMesh++); meshes[h] = mesh; return h; }
    public TextureHandle CreateTexture(Texture3DResource texture) { TextureHandle h = new(nextTexture++); textures[h] = texture; return h; }
    public ShaderHandle CreateShader(Shader3D shader) { ShaderHandle h = new(nextShader++); shaders[h] = shader; return h; }
    public MaterialHandle CreateMaterial(Material3D material) { MaterialHandle h = new(nextMaterial++); materials[h] = material; return h; }

    public bool TryGetMesh(MeshHandle handle, [NotNullWhen(true)] out Mesh3D? mesh) => meshes.TryGetValue(handle, out mesh);
    public bool TryGetTexture(TextureHandle handle, [NotNullWhen(true)] out Texture3DResource? texture) => textures.TryGetValue(handle, out texture);
    public bool TryGetShader(ShaderHandle handle, [NotNullWhen(true)] out Shader3D? shader) => shaders.TryGetValue(handle, out shader);
    public bool TryGetMaterial(MaterialHandle handle, [NotNullWhen(true)] out Material3D? material) => materials.TryGetValue(handle, out material);
}
