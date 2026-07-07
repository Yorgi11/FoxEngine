namespace FoxEngine.Physics3D;

public sealed class PhysicsHeightField3D : IDisposable
{
    private readonly IPhysicsHeightField3DBackend backend;
    private bool disposed;

    internal PhysicsHeightField3D(IPhysicsHeightField3DBackend backend)
    {
        this.backend = backend ?? throw new ArgumentNullException(nameof(backend));
    }

    internal IPhysicsHeightField3DBackend Backend => backend;

    public int CountX => backend.CountX;
    public int CountZ => backend.CountZ;
    public int CellCount => backend.CellCount;

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        backend.Dispose();
    }
}

public readonly struct PhysicsHeightField3DDesc
{
    public IReadOnlyList<float> Heights { get; init; }
    public IReadOnlyList<byte>? MaterialIndices { get; init; }
    public Vec3 Scale { get; init; }
    public int CountX { get; init; }
    public int CountZ { get; init; }
    public float GlobalMinimumHeight { get; init; }
    public float GlobalMaximumHeight { get; init; }
    public bool ClockwiseWinding { get; init; }
}
