namespace FoxEngine.Physics3D;

public sealed class PhysicsMesh3D : IDisposable
{
    private readonly IPhysicsMesh3DBackend backend;
    private bool disposed;

    internal PhysicsMesh3D(IPhysicsMesh3DBackend backend)
    {
        this.backend = backend ?? throw new ArgumentNullException(nameof(backend));
    }

    internal IPhysicsMesh3DBackend Backend => backend;

    public int VertexCount => backend.VertexCount;
    public int TriangleCount => backend.TriangleCount;

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        backend.Dispose();
    }
}

public readonly struct PhysicsMesh3DDesc
{
    public IReadOnlyList<Vec3> Vertices { get; init; }
    public IReadOnlyList<int> Indices { get; init; }
    public bool WeldVertices { get; init; }
    public float WeldTolerance { get; init; }
    public bool UseMedianSplit { get; init; }
    public bool IdentifyEdges { get; init; }
}
