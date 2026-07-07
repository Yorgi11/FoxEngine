namespace FoxEngine.Renderer3D;

internal sealed record RenderCommand3D
{
    public required MeshHandle Mesh { get; init; }
    public required MaterialHandle Material { get; init; }
    public required Transform3D Transform { get; init; }
    public required DrawMeshOptions Options { get; init; }
    public ulong SubmissionIndex { get; init; }
}
