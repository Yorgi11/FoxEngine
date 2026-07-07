using FoxEngine.Types;

namespace FoxEngine.Contracts.Collision;

public readonly struct Collider3DDesc
{
    public bool Enabled { get; init; }
    public ColliderShape3D Shape { get; init; }
    public CollisionLayer Layer { get; init; }
    public Vec3 Position { get; init; }
    public Vec3 Size { get; init; }
    public float Radius { get; init; }
    public float Height { get; init; }
    public IReadOnlyList<Vec3> Vertices { get; init; }
    public IReadOnlyList<int> Indices { get; init; }

    public static Collider3DDesc Box(Vec3 center, Vec3 size, CollisionLayer layer = CollisionLayer.layer1)
    {
        return new Collider3DDesc
        {
            Enabled = true,
            Shape = ColliderShape3D.Box,
            Layer = layer,
            Position = center,
            Size = size,
            Radius = 0.5f,
            Height = 2.0f,
            Vertices = Array.Empty<Vec3>(),
            Indices = Array.Empty<int>()
        };
    }

    public static Collider3DDesc Sphere(Vec3 center, float radius, CollisionLayer layer = CollisionLayer.layer1)
    {
        return Box(center, Vec3.One, layer) with
        {
            Shape = ColliderShape3D.Sphere,
            Radius = MathF.Max(0.0f, radius)
        };
    }

    public static Collider3DDesc Capsule(Vec3 center, float radius, float height, CollisionLayer layer = CollisionLayer.layer1)
    {
        radius = MathF.Max(0.0f, radius);
        return Box(center, Vec3.One, layer) with
        {
            Shape = ColliderShape3D.Capsule,
            Radius = radius,
            Height = MathF.Max(radius * 2.0f, height)
        };
    }

    public static Collider3DDesc Mesh(Vec3 position, IReadOnlyList<Vec3> vertices, IReadOnlyList<int> indices, CollisionLayer layer = CollisionLayer.layer1)
    {
        ArgumentNullException.ThrowIfNull(vertices);
        ArgumentNullException.ThrowIfNull(indices);

        return Box(position, Vec3.One, layer) with
        {
            Shape = ColliderShape3D.Mesh,
            Vertices = vertices.ToArray(),
            Indices = indices.ToArray()
        };
    }

    public Collider3DDesc Normalize()
    {
        return this with
        {
            Radius = MathF.Max(0.0f, Radius),
            Height = Shape == ColliderShape3D.Capsule ? MathF.Max(MathF.Max(0.0f, Radius) * 2.0f, Height) : Height,
            Vertices = Vertices?.ToArray() ?? Array.Empty<Vec3>(),
            Indices = Indices?.ToArray() ?? Array.Empty<int>()
        };
    }
}

public sealed class Collider3D
{
    private Collider3DDesc descriptor;

    public Collider3D(Collider3DDesc descriptor)
    {
        this.descriptor = descriptor.Normalize();
        Version = 1;
    }

    internal event Action<Collider3D>? Changed;

    public Collider3DDesc Descriptor => descriptor;
    public int Version { get; private set; }
    public bool Enabled => descriptor.Enabled;
    public ColliderShape3D Shape => descriptor.Shape;
    public CollisionLayer Layer => descriptor.Layer;
    public Vec3 Position => descriptor.Position;
    public Vec3 Size => descriptor.Size;
    public float Radius => descriptor.Radius;
    public float Height => descriptor.Height;
    public IReadOnlyList<Vec3> Vertices => descriptor.Vertices;
    public IReadOnlyList<int> Indices => descriptor.Indices;

    public Bounds3D Bounds => descriptor.Shape switch
    {
        ColliderShape3D.Sphere => new Bounds3D(descriptor.Position, new Vec3(descriptor.Radius * 2.0f)),
        ColliderShape3D.Capsule => new Bounds3D(descriptor.Position, new Vec3(descriptor.Radius * 2.0f, MathF.Max(descriptor.Height, descriptor.Radius * 2.0f), descriptor.Radius * 2.0f)),
        ColliderShape3D.Mesh => MeshBounds(descriptor.Position, descriptor.Vertices),
        _ => new Bounds3D(descriptor.Position, descriptor.Size)
    };

    public Vec3 CapsuleA => descriptor.Position + (Vec3.Down * MathF.Max(0.0f, (descriptor.Height * 0.5f) - descriptor.Radius));
    public Vec3 CapsuleB => descriptor.Position + (Vec3.Up * MathF.Max(0.0f, (descriptor.Height * 0.5f) - descriptor.Radius));

    public static Collider3D Box(Vec3 center, Vec3 size, CollisionLayer layer = CollisionLayer.layer1) => new(Collider3DDesc.Box(center, size, layer));
    public static Collider3D Sphere(Vec3 center, float radius, CollisionLayer layer = CollisionLayer.layer1) => new(Collider3DDesc.Sphere(center, radius, layer));
    public static Collider3D Capsule(Vec3 center, float radius, float height, CollisionLayer layer = CollisionLayer.layer1) => new(Collider3DDesc.Capsule(center, radius, height, layer));
    public static Collider3D Mesh(Vec3 position, IReadOnlyList<Vec3> vertices, IReadOnlyList<int> indices, CollisionLayer layer = CollisionLayer.layer1) => new(Collider3DDesc.Mesh(position, vertices, indices, layer));

    public void Apply(Collider3DDesc desc)
    {
        SetDescriptor(desc);
    }

    public void SetEnabled(bool enabled) => SetDescriptor(descriptor with { Enabled = enabled });
    public void SetLayer(CollisionLayer layer) => SetDescriptor(descriptor with { Layer = layer });
    public void SetPosition(Vec3 position) => SetDescriptor(descriptor with { Position = position });
    public void SetBox(Vec3 center, Vec3 size, CollisionLayer? layer = null) => SetDescriptor(Collider3DDesc.Box(center, size, layer ?? descriptor.Layer) with { Enabled = descriptor.Enabled });
    public void SetSphere(Vec3 center, float radius, CollisionLayer? layer = null) => SetDescriptor(Collider3DDesc.Sphere(center, radius, layer ?? descriptor.Layer) with { Enabled = descriptor.Enabled });
    public void SetCapsule(Vec3 center, float radius, float height, CollisionLayer? layer = null) => SetDescriptor(Collider3DDesc.Capsule(center, radius, height, layer ?? descriptor.Layer) with { Enabled = descriptor.Enabled });
    public void SetMesh(Vec3 position, IReadOnlyList<Vec3> vertices, IReadOnlyList<int> indices, CollisionLayer? layer = null) => SetDescriptor(Collider3DDesc.Mesh(position, vertices, indices, layer ?? descriptor.Layer) with { Enabled = descriptor.Enabled });

    private void SetDescriptor(Collider3DDesc value)
    {
        descriptor = value.Normalize();
        Version++;
        Changed?.Invoke(this);
    }

    private static Bounds3D MeshBounds(Vec3 position, IReadOnlyList<Vec3> vertices)
    {
        if (vertices.Count == 0)
            return new Bounds3D(position, Vec3.Zero);

        Vec3 min = position + vertices[0];
        Vec3 max = min;
        for (int i = 1; i < vertices.Count; i++)
        {
            Vec3 point = position + vertices[i];
            min = new Vec3(MathF.Min(min.x, point.x), MathF.Min(min.y, point.y), MathF.Min(min.z, point.z));
            max = new Vec3(MathF.Max(max.x, point.x), MathF.Max(max.y, point.y), MathF.Max(max.z, point.z));
        }

        return Bounds3D.FromMinMax(min, max);
    }
}
