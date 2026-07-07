using System.Runtime.InteropServices;
using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Collision;
using FoxEngine.Physics3D.Box3D.Native;

namespace FoxEngine.Collision;

internal sealed class Collision3DSystem : ICollision3D, IDisposable
{
    private const float Epsilon = 0.000001f;
    private static readonly Box3DNative.OverlapResultCallback OverlapCallback = OnOverlapResult;
    private static readonly Box3DNative.CastResultCallback CastCallback = OnCastResult;

    private readonly List<Collider3D> colliders = [];
    private readonly Dictionary<(CollisionLayer, CollisionLayer), bool> collisionMatrix = [];
    private readonly Dictionary<Collider3D, NativeCollider3D> nativeColliders = [];
    private readonly HashSet<Collider3D> dirtyColliders = [];
    private readonly Dictionary<ulong, Collider3D> shapeColliders = [];
    private B3WorldId queryWorld;
    private int filterVersion;
    private bool disposed;

    public CapabilityId CapabilityId => Capabilities.Collision3D;
    public IReadOnlyList<Collider3D> Colliders => colliders;

    public Collider3D AddCollider(Collider3D collider)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        ArgumentNullException.ThrowIfNull(collider);
        if (!colliders.Contains(collider))
        {
            colliders.Add(collider);
            collider.Changed += MarkDirty;
            SyncCollider(collider);
        }
        return collider;
    }

    public Collider3D AddBox(Vec3 center, Vec3 size, CollisionLayer layer = CollisionLayer.layer1) => AddCollider(Collider3D.Box(center, size, layer));
    public Collider3D AddSphere(Vec3 center, float radius, CollisionLayer layer = CollisionLayer.layer1) => AddCollider(Collider3D.Sphere(center, radius, layer));
    public Collider3D AddCapsule(Vec3 center, float radius, float height, CollisionLayer layer = CollisionLayer.layer1) => AddCollider(Collider3D.Capsule(center, radius, height, layer));
    public Collider3D AddMesh(Vec3 position, IReadOnlyList<Vec3> vertices, IReadOnlyList<int> indices, CollisionLayer layer = CollisionLayer.layer1) => AddCollider(Collider3D.Mesh(position, vertices, indices, layer));

    public bool RemoveCollider(Collider3D collider)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        bool removed = colliders.Remove(collider);
        if (removed)
        {
            collider.Changed -= MarkDirty;
            DestroyNativeCollider(collider);
            dirtyColliders.Remove(collider);
        }
        return removed;
    }

    public void ClearColliders()
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        foreach (Collider3D collider in colliders)
            collider.Changed -= MarkDirty;
        colliders.Clear();
        dirtyColliders.Clear();
        ClearNativeColliders();
    }

    public void SetLayersCollide(CollisionLayer a, CollisionLayer b, bool shouldCollide)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        collisionMatrix[(a, b)] = shouldCollide;
        collisionMatrix[(b, a)] = shouldCollide;
        filterVersion++;
        foreach (Collider3D collider in colliders)
            dirtyColliders.Add(collider);
    }

    public bool GetLayersCollide(CollisionLayer a, CollisionLayer b)
    {
        return !collisionMatrix.TryGetValue((a, b), out bool shouldCollide) || shouldCollide;
    }

    public bool Overlaps(Collider3D a, Collider3D b)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);

        if (!a.Enabled || !b.Enabled || !GetLayersCollide(a.Layer, b.Layer))
            return false;

        if (colliders.Contains(a) && colliders.Contains(b))
            return OverlapCollider(a).Contains(b);

        return NarrowOverlaps(a, b);
    }

    public IReadOnlyList<Collider3D> OverlapCollider(Collider3D collider)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        ArgumentNullException.ThrowIfNull(collider);

        if (!collider.Enabled)
            return [];

        SyncNativeColliders();
        OverlapQueryContext context = new(shapeColliders);
        GCHandle handle = GCHandle.Alloc(context);
        try
        {
            Bounds3D bounds = collider.Bounds.Expand(Epsilon);
            Box3DNative.b3World_OverlapAABB(
                queryWorld,
                ToAabb(bounds),
                CreateQueryFilter(LayerBit(collider.Layer), LayerCollisionMask(collider.Layer)),
                OverlapCallback,
                GCHandle.ToIntPtr(handle));
        }
        finally
        {
            handle.Free();
        }

        List<Collider3D> hits = [];
        foreach (Collider3D candidate in context.Hits)
        {
            if (!ReferenceEquals(candidate, collider) && NarrowOverlaps(collider, candidate))
                hits.Add(candidate);
        }

        return hits;
    }

    public RaycastHit3D Raycast(Vec3 start, Vec3 end, params int[] layers)
    {
        RaycastHit3D[] hits = RaycastAll(start, end, layers);
        return hits.Length > 0 ? hits[0] : default;
    }

    public RaycastHit3D[] RaycastAll(Vec3 start, Vec3 end, params int[] layers)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        Vec3 translation = end - start;
        float segmentLength = translation.Length;
        if (segmentLength <= Epsilon)
            return [];

        SyncNativeColliders();
        RaycastQueryContext context = new(shapeColliders, start, translation, segmentLength);
        GCHandle handle = GCHandle.Alloc(context);
        try
        {
            ulong layerMask = LayerMaskFromParams(layers);
            Box3DNative.b3World_CastRay(
                queryWorld,
                B3Vec3.From(start),
                B3Vec3.From(translation),
                CreateQueryFilter(layerMask, layerMask),
                CastCallback,
                GCHandle.ToIntPtr(handle));
        }
        finally
        {
            handle.Free();
        }

        context.Hits.Sort((a, b) => a.distance.CompareTo(b.distance));
        return [.. context.Hits];
    }

    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;
        ResetQueryWorld();
    }

    private void EnsureQueryWorld()
    {
        if (!queryWorld.IsNull)
            return;

        Box3DNativeLibrary.EnsureLoaded();

        B3WorldDef worldDef = Box3DNative.b3DefaultWorldDef();
        worldDef.Gravity = new B3Vec3(0.0f, 0.0f, 0.0f);
        worldDef.EnableSleep = false;
        worldDef.WorkerCount = 1;
        queryWorld = Box3DNative.b3CreateWorld(in worldDef);
        if (queryWorld.IsNull || !Box3DNative.b3World_IsValid(queryWorld))
            throw new InvalidOperationException("Box3D failed to create the Collision3D query world.");
    }

    private void SyncNativeColliders()
    {
        EnsureQueryWorld();

        foreach (Collider3D collider in dirtyColliders.ToArray())
            SyncCollider(collider);

        dirtyColliders.Clear();
    }

    private void SyncCollider(Collider3D collider)
    {
        EnsureQueryWorld();

        if (!colliders.Contains(collider) || !collider.Enabled)
        {
            DestroyNativeCollider(collider);
            return;
        }

        if (!nativeColliders.TryGetValue(collider, out NativeCollider3D? native))
        {
            ColliderSnapshot createdSnapshot = ColliderSnapshot.Capture(collider);
            CreateNativeCollider(collider, createdSnapshot);
            return;
        }

        if (native.Version == collider.Version && native.FilterVersion == filterVersion)
            return;

        ColliderSnapshot snapshot = ColliderSnapshot.Capture(collider);
        if (native.Snapshot.RequiresRecreate(snapshot))
        {
            DestroyNativeCollider(collider);
            CreateNativeCollider(collider, snapshot);
            return;
        }

        if (!Same(native.Snapshot.BodyPosition, snapshot.BodyPosition))
            Box3DNative.b3Body_SetTransform(native.BodyId, B3Vec3.From(snapshot.BodyPosition), B3Quat.From(Quat.Identity));

        if (native.FilterVersion != filterVersion || native.Snapshot.Layer != snapshot.Layer)
        {
            Box3DNative.b3Shape_SetFilter(native.ShapeId, CreateShapeFilter(snapshot.Layer), invokeContacts: false);
            native.FilterVersion = filterVersion;
        }

        native.Snapshot = snapshot;
        native.Version = collider.Version;
    }

    private void ClearNativeColliders()
    {
        foreach (Collider3D collider in nativeColliders.Keys.ToArray())
            DestroyNativeCollider(collider);
    }

    private void ResetQueryWorld()
    {
        shapeColliders.Clear();
        nativeColliders.Clear();
        if (!queryWorld.IsNull)
        {
            Box3DNative.b3DestroyWorld(queryWorld);
            queryWorld = default;
        }
    }

    private void CreateNativeCollider(Collider3D collider, ColliderSnapshot snapshot)
    {
        B3BodyDef bodyDef = Box3DNative.b3DefaultBodyDef();
        bodyDef.Type = B3BodyType.Static;
        bodyDef.Position = B3Vec3.From(snapshot.BodyPosition);
        B3BodyId bodyId = Box3DNative.b3CreateBody(queryWorld, in bodyDef);
        if (bodyId.IsNull || !Box3DNative.b3Body_IsValid(bodyId))
            throw new InvalidOperationException("Box3D failed to create a Collision3D query body.");

        B3ShapeDef shapeDef = Box3DNative.b3DefaultShapeDef();
        shapeDef.Filter = CreateShapeFilter(snapshot.Layer);
        shapeDef.Density = 0.0f;
        shapeDef.UpdateBodyMass = false;

        B3ShapeId shapeId = snapshot.Shape switch
        {
            ColliderShape3D.Sphere => CreateNativeSphere(bodyId, shapeDef, snapshot),
            ColliderShape3D.Capsule => CreateNativeCapsule(bodyId, shapeDef, snapshot),
            _ => CreateNativeBox(bodyId, shapeDef, snapshot)
        };

        if (shapeId.IsNull || !Box3DNative.b3Shape_IsValid(shapeId))
            throw new InvalidOperationException("Box3D failed to create a Collision3D query shape.");

        nativeColliders[collider] = new NativeCollider3D(bodyId, shapeId, snapshot, filterVersion, collider.Version);
        shapeColliders[shapeId.Packed] = collider;
    }

    private void DestroyNativeCollider(Collider3D collider)
    {
        if (!nativeColliders.Remove(collider, out NativeCollider3D? native))
            return;

        shapeColliders.Remove(native.ShapeId.Packed);
        if (!native.BodyId.IsNull && Box3DNative.b3Body_IsValid(native.BodyId))
            Box3DNative.b3DestroyBody(native.BodyId);
    }

    private static B3ShapeId CreateNativeSphere(B3BodyId bodyId, B3ShapeDef shapeDef, ColliderSnapshot snapshot)
    {
        B3Sphere sphere = new()
        {
            Center = new B3Vec3(0.0f, 0.0f, 0.0f),
            Radius = MathF.Max(snapshot.Radius, Epsilon)
        };
        return Box3DNative.b3CreateSphereShape(bodyId, in shapeDef, in sphere);
    }

    private static B3ShapeId CreateNativeCapsule(B3BodyId bodyId, B3ShapeDef shapeDef, ColliderSnapshot snapshot)
    {
        B3Capsule capsule = new()
        {
            Center1 = B3Vec3.From(snapshot.CapsuleA - snapshot.Position),
            Center2 = B3Vec3.From(snapshot.CapsuleB - snapshot.Position),
            Radius = MathF.Max(snapshot.Radius, Epsilon)
        };
        return Box3DNative.b3CreateCapsuleShape(bodyId, in shapeDef, in capsule);
    }

    private static unsafe B3ShapeId CreateNativeBox(B3BodyId bodyId, B3ShapeDef shapeDef, ColliderSnapshot snapshot)
    {
        Vec3 halfExtents = snapshot.Shape == ColliderShape3D.Mesh
            ? snapshot.Bounds.Extents
            : snapshot.Size * 0.5f;

        halfExtents = new Vec3(
            MathF.Max(MathF.Abs(halfExtents.x), Epsilon),
            MathF.Max(MathF.Abs(halfExtents.y), Epsilon),
            MathF.Max(MathF.Abs(halfExtents.z), Epsilon));

        B3BoxHull hull = Box3DNative.b3MakeBoxHull(halfExtents.x, halfExtents.y, halfExtents.z);
        return Box3DNative.b3CreateHullShape(bodyId, in shapeDef, &hull.Base);
    }

    private B3Filter CreateShapeFilter(CollisionLayer layer)
    {
        return new B3Filter
        {
            CategoryBits = LayerBit(layer),
            MaskBits = LayerCollisionMask(layer),
            GroupIndex = 0
        };
    }

    private ulong LayerCollisionMask(CollisionLayer layer)
    {
        ulong mask = 0;
        foreach (CollisionLayer other in Enum.GetValues<CollisionLayer>())
        {
            if (GetLayersCollide(layer, other))
                mask |= LayerBit(other);
        }
        return mask;
    }

    private static B3QueryFilter CreateQueryFilter(ulong categoryBits, ulong maskBits)
    {
        return new B3QueryFilter
        {
            CategoryBits = categoryBits,
            MaskBits = maskBits,
            Id = 0,
            Name = IntPtr.Zero
        };
    }

    private static ulong LayerBit(CollisionLayer layer)
    {
        int value = (int)layer;
        if (value < 0 || value >= 64)
            return 0;
        return 1UL << value;
    }

    private static ulong LayerMaskFromParams(int[] layers)
    {
        if (layers.Length == 0)
        {
            ulong all = 0;
            foreach (CollisionLayer layer in Enum.GetValues<CollisionLayer>())
                all |= LayerBit(layer);
            return all;
        }

        ulong mask = 0;
        foreach (int layer in layers)
        {
            if (Enum.IsDefined(typeof(CollisionLayer), layer))
                mask |= LayerBit((CollisionLayer)layer);
        }
        return mask;
    }

    private static B3Aabb ToAabb(Bounds3D bounds)
    {
        return new B3Aabb
        {
            LowerBound = B3Vec3.From(bounds.Min),
            UpperBound = B3Vec3.From(bounds.Max)
        };
    }

    private static bool OnOverlapResult(B3ShapeId shapeId, IntPtr context)
    {
        GCHandle handle = GCHandle.FromIntPtr(context);
        OverlapQueryContext query = (OverlapQueryContext)handle.Target!;
        if (query.ShapeColliders.TryGetValue(shapeId.Packed, out Collider3D? collider))
            query.Hits.Add(collider);
        return true;
    }

    private static float OnCastResult(
        B3ShapeId shapeId,
        B3Vec3 point,
        B3Vec3 normal,
        float fraction,
        ulong userMaterialId,
        int triangleIndex,
        int childIndex,
        IntPtr context)
    {
        GCHandle handle = GCHandle.FromIntPtr(context);
        RaycastQueryContext query = (RaycastQueryContext)handle.Target!;
        if (!query.ShapeColliders.TryGetValue(shapeId.Packed, out Collider3D? collider))
            return 1.0f;

        if (collider.Shape == ColliderShape3D.Mesh)
        {
            if (TryRaycastMesh(query.Start, query.Translation, collider, out RaycastHit3D meshHit))
                query.Hits.Add(meshHit);
            return 1.0f;
        }

        query.Hits.Add(new RaycastHit3D(collider, point.ToVec3(), normal.ToVec3(), fraction * query.SegmentLength));
        return 1.0f;
    }

    private bool NarrowOverlaps(Collider3D a, Collider3D b)
    {
        if (!a.Enabled || !b.Enabled || !GetLayersCollide(a.Layer, b.Layer))
            return false;

        if (!a.Bounds.Intersects(b.Bounds))
            return false;

        return (a.Shape, b.Shape) switch
        {
            (ColliderShape3D.Sphere, ColliderShape3D.Sphere) => SphereSphere(a, b),
            (ColliderShape3D.Sphere, ColliderShape3D.Box) => SphereBox(a, b),
            (ColliderShape3D.Box, ColliderShape3D.Sphere) => SphereBox(b, a),
            (ColliderShape3D.Capsule, ColliderShape3D.Sphere) => CapsuleSphere(a, b),
            (ColliderShape3D.Sphere, ColliderShape3D.Capsule) => CapsuleSphere(b, a),
            (ColliderShape3D.Capsule, ColliderShape3D.Capsule) => CapsuleCapsule(a, b),
            (ColliderShape3D.Mesh, _) or (_, ColliderShape3D.Mesh) => true,
            _ => true
        };
    }

    private static bool SphereSphere(Collider3D a, Collider3D b)
    {
        float radius = a.Radius + b.Radius;
        return (a.Position - b.Position).LengthSquared <= radius * radius;
    }

    private static bool SphereBox(Collider3D sphere, Collider3D box)
    {
        Bounds3D bounds = box.Bounds;
        Vec3 closest = Clamp(sphere.Position, bounds.Min, bounds.Max);
        return (sphere.Position - closest).LengthSquared <= sphere.Radius * sphere.Radius;
    }

    private static bool CapsuleSphere(Collider3D capsule, Collider3D sphere)
    {
        Vec3 closest = ClosestPointOnSegment(sphere.Position, capsule.CapsuleA, capsule.CapsuleB);
        float radius = capsule.Radius + sphere.Radius;
        return (sphere.Position - closest).LengthSquared <= radius * radius;
    }

    private static bool CapsuleCapsule(Collider3D a, Collider3D b)
    {
        float radius = a.Radius + b.Radius;
        return SegmentSegmentDistanceSquared(a.CapsuleA, a.CapsuleB, b.CapsuleA, b.CapsuleB) <= radius * radius;
    }

    private static bool TryRaycastMesh(Vec3 start, Vec3 translation, Collider3D collider, out RaycastHit3D hit)
    {
        float segmentLength = translation.Length;
        float bestT = float.PositiveInfinity;
        Vec3 bestNormal = Vec3.Zero;

        for (int i = 0; i + 2 < collider.Indices.Count; i += 3)
        {
            Vec3 a = collider.Position + collider.Vertices[collider.Indices[i]];
            Vec3 b = collider.Position + collider.Vertices[collider.Indices[i + 1]];
            Vec3 c = collider.Position + collider.Vertices[collider.Indices[i + 2]];
            if (TryRayTriangle(start, translation, a, b, c, out float t, out Vec3 normal) && t >= 0.0f && t <= 1.0f && t < bestT)
            {
                bestT = t;
                bestNormal = normal;
            }
        }

        if (!float.IsFinite(bestT))
        {
            hit = default;
            return false;
        }

        Vec3 point = start + (translation * bestT);
        hit = new RaycastHit3D(collider, point, bestNormal, bestT * segmentLength);
        return true;
    }

    private static bool TryRayTriangle(Vec3 origin, Vec3 direction, Vec3 a, Vec3 b, Vec3 c, out float t, out Vec3 normal)
    {
        normal = Vec3.Cross(b - a, c - a).Normalized;
        Vec3 edge1 = b - a;
        Vec3 edge2 = c - a;
        Vec3 h = Vec3.Cross(direction, edge2);
        float det = Vec3.Dot(edge1, h);
        if (MathF.Abs(det) <= Epsilon)
        {
            t = 0.0f;
            return false;
        }

        float invDet = 1.0f / det;
        Vec3 s = origin - a;
        float u = invDet * Vec3.Dot(s, h);
        if (u < 0.0f || u > 1.0f) { t = 0.0f; return false; }
        Vec3 q = Vec3.Cross(s, edge1);
        float v = invDet * Vec3.Dot(direction, q);
        if (v < 0.0f || u + v > 1.0f) { t = 0.0f; return false; }
        t = invDet * Vec3.Dot(edge2, q);
        return t >= 0.0f && t <= 1.0f;
    }

    private static Vec3 ClosestPointOnSegment(Vec3 point, Vec3 a, Vec3 b)
    {
        Vec3 ab = b - a;
        float lengthSquared = ab.LengthSquared;
        if (lengthSquared <= Epsilon)
            return a;
        float t = System.Math.Clamp(Vec3.Dot(point - a, ab) / lengthSquared, 0.0f, 1.0f);
        return a + (ab * t);
    }

    private static float SegmentSegmentDistanceSquared(Vec3 p1, Vec3 q1, Vec3 p2, Vec3 q2)
    {
        Vec3 d1 = q1 - p1;
        Vec3 d2 = q2 - p2;
        Vec3 r = p1 - p2;
        float a = Vec3.Dot(d1, d1);
        float e = Vec3.Dot(d2, d2);
        float f = Vec3.Dot(d2, r);
        float s;
        float t;

        if (a <= Epsilon && e <= Epsilon)
            return (p1 - p2).LengthSquared;
        if (a <= Epsilon)
        {
            s = 0.0f;
            t = System.Math.Clamp(f / e, 0.0f, 1.0f);
        }
        else
        {
            float c = Vec3.Dot(d1, r);
            if (e <= Epsilon)
            {
                t = 0.0f;
                s = System.Math.Clamp(-c / a, 0.0f, 1.0f);
            }
            else
            {
                float b = Vec3.Dot(d1, d2);
                float denominator = (a * e) - (b * b);
                s = denominator != 0.0f ? System.Math.Clamp(((b * f) - (c * e)) / denominator, 0.0f, 1.0f) : 0.0f;
                t = ((b * s) + f) / e;
                if (t < 0.0f) { t = 0.0f; s = System.Math.Clamp(-c / a, 0.0f, 1.0f); }
                else if (t > 1.0f) { t = 1.0f; s = System.Math.Clamp((b - c) / a, 0.0f, 1.0f); }
            }
        }

        Vec3 c1 = p1 + (d1 * s);
        Vec3 c2 = p2 + (d2 * t);
        return (c1 - c2).LengthSquared;
    }

    private static Vec3 Clamp(Vec3 value, Vec3 min, Vec3 max)
    {
        return new Vec3(
            System.Math.Clamp(value.x, min.x, max.x),
            System.Math.Clamp(value.y, min.y, max.y),
            System.Math.Clamp(value.z, min.z, max.z));
    }

    private static bool Same(Vec3 a, Vec3 b)
    {
        return a.x == b.x && a.y == b.y && a.z == b.z;
    }

    private void MarkDirty(Collider3D collider)
    {
        if (!disposed)
            dirtyColliders.Add(collider);
    }

    private sealed class NativeCollider3D
    {
        public NativeCollider3D(B3BodyId bodyId, B3ShapeId shapeId, ColliderSnapshot snapshot, int filterVersion, int version)
        {
            BodyId = bodyId;
            ShapeId = shapeId;
            Snapshot = snapshot;
            FilterVersion = filterVersion;
            Version = version;
        }

        public B3BodyId BodyId { get; }
        public B3ShapeId ShapeId { get; }
        public ColliderSnapshot Snapshot { get; set; }
        public int FilterVersion { get; set; }
        public int Version { get; set; }
    }

    private readonly struct ColliderSnapshot
    {
        private ColliderSnapshot(
            bool enabled,
            ColliderShape3D shape,
            CollisionLayer layer,
            Vec3 position,
            Vec3 size,
            float radius,
            float height,
            Bounds3D bounds,
            int vertexCount,
            int indexCount)
        {
            Enabled = enabled;
            Shape = shape;
            Layer = layer;
            Position = position;
            Size = size;
            Radius = radius;
            Height = height;
            Bounds = bounds;
            VertexCount = vertexCount;
            IndexCount = indexCount;
        }

        public bool Enabled { get; }
        public ColliderShape3D Shape { get; }
        public CollisionLayer Layer { get; }
        public Vec3 Position { get; }
        public Vec3 Size { get; }
        public float Radius { get; }
        public float Height { get; }
        public Bounds3D Bounds { get; }
        public int VertexCount { get; }
        public int IndexCount { get; }
        public Vec3 BodyPosition => Shape == ColliderShape3D.Mesh ? Bounds.Center : Position;
        public Vec3 CapsuleA => Position + (Vec3.Down * MathF.Max(0.0f, (Height * 0.5f) - Radius));
        public Vec3 CapsuleB => Position + (Vec3.Up * MathF.Max(0.0f, (Height * 0.5f) - Radius));

        public static ColliderSnapshot Capture(Collider3D collider)
        {
            Collider3DDesc desc = collider.Descriptor;
            return new ColliderSnapshot(
                desc.Enabled,
                desc.Shape,
                desc.Layer,
                desc.Position,
                desc.Size,
                desc.Radius,
                desc.Height,
                collider.Bounds,
                desc.Vertices.Count,
                desc.Indices.Count);
        }

        public bool RequiresRecreate(ColliderSnapshot other)
        {
            if (Enabled != other.Enabled ||
                Shape != other.Shape ||
                VertexCount != other.VertexCount ||
                IndexCount != other.IndexCount)
            {
                return true;
            }

            return Shape switch
            {
                ColliderShape3D.Sphere => Radius != other.Radius,
                ColliderShape3D.Capsule => Radius != other.Radius || Height != other.Height,
                ColliderShape3D.Mesh => !Same(Bounds.Size, other.Bounds.Size),
                _ => !Same(Size, other.Size)
            };
        }
    }

    private sealed class OverlapQueryContext
    {
        public OverlapQueryContext(Dictionary<ulong, Collider3D> shapeColliders)
        {
            ShapeColliders = shapeColliders;
        }

        public Dictionary<ulong, Collider3D> ShapeColliders { get; }
        public List<Collider3D> Hits { get; } = [];
    }

    private sealed class RaycastQueryContext
    {
        public RaycastQueryContext(Dictionary<ulong, Collider3D> shapeColliders, Vec3 start, Vec3 translation, float segmentLength)
        {
            ShapeColliders = shapeColliders;
            Start = start;
            Translation = translation;
            SegmentLength = segmentLength;
        }

        public Dictionary<ulong, Collider3D> ShapeColliders { get; }
        public Vec3 Start { get; }
        public Vec3 Translation { get; }
        public float SegmentLength { get; }
        public List<RaycastHit3D> Hits { get; } = [];
    }
}
