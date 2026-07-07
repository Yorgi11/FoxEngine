namespace FoxEngine.Renderer2D;

internal sealed class VectorPolygon2D
{
    public required IReadOnlyList<Vec2> Points { get; init; }
    public required IReadOnlyList<Vertex2D> Vertices { get; init; }
    public required IReadOnlyList<ushort> Indices { get; init; }
}
