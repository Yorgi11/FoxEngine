namespace FoxEngine.Renderer3D;

internal sealed class Mesh3D
{
    public required Vertex3D[] Vertices { get; init; }
    public required uint[] Indices { get; init; }
    public required Bounds3D Bounds { get; init; }
}
