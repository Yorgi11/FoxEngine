using FoxEngine.Contracts.Capabilities;
using FoxEngine.Types;

namespace FoxEngine.Contracts.Graphics;

public enum DepthMode
{
    Default,
    Disabled,
    ReadOnly,
    ReadWrite
}

public enum CullMode
{
    None,
    Front,
    Back
}

public readonly record struct Render3DBeginInfo
{
    public required Camera3DHandle Camera { get; init; }
    public required Vec2 ViewSize { get; init; }
    public Color ClearColor { get; init; }
    public bool ClearTarget { get; init; }
    public bool ClearDepth { get; init; }
}

public readonly record struct DrawMeshOptions
{
    public int Layer { get; init; }
    public DepthMode DepthMode { get; init; }
    public CullMode CullMode { get; init; }
    public bool CastShadows { get; init; }
    public bool ReceiveShadows { get; init; }
}

public readonly record struct Renderer3DStats
{
    public required int SubmittedMeshes { get; init; }
    public required int VisibleMeshes { get; init; }
    public required int CulledMeshes { get; init; }
    public required int DrawCalls { get; init; }
    public required int Batches { get; init; }
    public required int MaterialSwitches { get; init; }
    public required int ShaderSwitches { get; init; }
    public int VertexCount { get; init; }
    public int IndexCount { get; init; }
}

public readonly record struct Vertex3D
{
    public required Vec3 Position { get; init; }
    public required Vec3 Normal { get; init; }
    public required Vec2 TexCoord { get; init; }
    public Color Color { get; init; }
}

public interface IRenderer3D : IEngineCapability
{
    Camera3DHandle CreatePerspectiveCamera(
        Vec3 position,
        Quat rotation,
        float verticalFovDegrees,
        float aspectRatio,
        float nearPlane,
        float farPlane);

    void SetCameraTransform(Camera3DHandle camera, in Transform3D transform);

    void SetCameraPerspective(
        Camera3DHandle camera,
        float verticalFovDegrees,
        float aspectRatio,
        float nearPlane,
        float farPlane);

    MeshHandle CreateMesh(ReadOnlySpan<Vertex3D> vertices, ReadOnlySpan<uint> indices);

    MeshHandle CreateCubeMesh();

    MeshHandle CreatePlaneMesh();

    TextureHandle CreateTexture2D(int width, int height, ReadOnlySpan<byte> rgba32Data);

    TextureHandle CreateCheckerTexture(int width = 64, int height = 64, int cellSize = 8);

    ShaderHandle CreateShader(string name, string hlslSource);

    MaterialHandle CreateMaterial(ShaderHandle shader, Color baseColor, TextureHandle mainTexture);

    void SetMaterialColor(MaterialHandle material, Color color);

    void SetMaterialTexture(MaterialHandle material, TextureHandle texture);

    void Begin(in Render3DBeginInfo beginInfo);

    void DrawMesh(MeshHandle mesh, MaterialHandle material, in Transform3D transform, in DrawMeshOptions options);

    void End();

    Renderer3DStats GetStats();
}
