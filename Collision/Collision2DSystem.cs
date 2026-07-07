using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Collision;

namespace FoxEngine.Collision;

internal sealed class Collision2DSystem : ICollision2D
{
    private const float Epsilon = 0.000001f;
    private readonly List<Collider2D> colliders = [];
    private readonly Dictionary<(CollisionLayer, CollisionLayer), bool> collisionMatrix = [];

    public CapabilityId CapabilityId => Capabilities.Collision2D;
    public IReadOnlyList<Collider2D> Colliders => colliders;

    public Collider2D AddCollider(Collider2D collider)
    {
        ArgumentNullException.ThrowIfNull(collider);

        if (!colliders.Contains(collider))
            colliders.Add(collider);

        return collider;
    }

    public Collider2D AddBox(Vec2 center, Vec2 size, CollisionLayer layer = CollisionLayer.layer1)
        => AddCollider(Collider2D.Box(center, size, layer));

    public Collider2D AddCircle(Vec2 center, float radius, CollisionLayer layer = CollisionLayer.layer1)
        => AddCollider(Collider2D.Circle(center, radius, layer));

    public Collider2D AddPolygon(Vec2 position, IReadOnlyList<Vec2> points, CollisionLayer layer = CollisionLayer.layer1)
        => AddCollider(Collider2D.Polygon(position, points, layer));

    public bool RemoveCollider(Collider2D collider) => colliders.Remove(collider);

    public void ClearColliders()
    {
        colliders.Clear();
    }

    public void SetLayersCollide(CollisionLayer a, CollisionLayer b, bool shouldCollide)
    {
        collisionMatrix[(a, b)] = shouldCollide;
        collisionMatrix[(b, a)] = shouldCollide;
    }

    public bool GetLayersCollide(CollisionLayer a, CollisionLayer b)
    {
        return !collisionMatrix.TryGetValue((a, b), out bool shouldCollide) || shouldCollide;
    }

    public bool Overlaps(Collider2D a, Collider2D b)
    {
        if (!a.enabled || !b.enabled || !GetLayersCollide(a.layer, b.layer))
            return false;

        return (a.shape, b.shape) switch
        {
            (ColliderShape2D.Circle, ColliderShape2D.Circle) => CircleCircle(a, b),
            (ColliderShape2D.Circle, ColliderShape2D.Box) => CircleBox(a, b),
            (ColliderShape2D.Box, ColliderShape2D.Circle) => CircleBox(b, a),
            (ColliderShape2D.Polygon, ColliderShape2D.Circle) => PolygonCircle(a, b),
            (ColliderShape2D.Circle, ColliderShape2D.Polygon) => PolygonCircle(b, a),
            (ColliderShape2D.Polygon, _) => PolygonPolygon(a, ToPolygon(b)),
            (_, ColliderShape2D.Polygon) => PolygonPolygon(ToPolygon(a), b),
            _ => a.Bounds.Intersects(b.Bounds)
        };
    }

    public IReadOnlyList<Collider2D> OverlapCollider(Collider2D collider)
    {
        List<Collider2D> hits = [];
        foreach (Collider2D candidate in colliders)
        {
            if (ReferenceEquals(candidate, collider))
                continue;

            if (Overlaps(collider, candidate))
                hits.Add(candidate);
        }

        return hits;
    }

    public RaycastHit2D Raycast(Vec2 start, Vec2 end, params int[] layers)
    {
        RaycastHit2D[] hits = RaycastAll(start, end, layers);
        return hits.Length > 0 ? hits[0] : default;
    }

    public RaycastHit2D[] RaycastAll(Vec2 start, Vec2 end, params int[] layers)
    {
        HashSet<CollisionLayer> layerFilter = BuildLayerFilter(layers);
        List<RaycastHit2D> hits = [];

        foreach (Collider2D collider in colliders)
        {
            if (!collider.enabled || !layerFilter.Contains(collider.layer))
                continue;

            if (TryRaycastCollider(start, end, collider, out RaycastHit2D hit))
                hits.Add(hit);
        }

        hits.Sort((a, b) => a.distance.CompareTo(b.distance));
        return [.. hits];
    }

    private static bool CircleCircle(Collider2D a, Collider2D b)
    {
        float radius = a.radius + b.radius;
        return (a.position - b.position).LengthSquared <= radius * radius;
    }

    private static bool CircleBox(Collider2D circle, Collider2D box)
    {
        Bounds2D bounds = box.Bounds;
        Vec2 closest = new(
            System.Math.Clamp(circle.position.x, bounds.Min.x, bounds.Max.x),
            System.Math.Clamp(circle.position.y, bounds.Min.y, bounds.Max.y));
        return (circle.position - closest).LengthSquared <= circle.radius * circle.radius;
    }

    private static bool PolygonCircle(Collider2D polygon, Collider2D circle)
    {
        Vec2[] points = WorldPoints(polygon);
        if (points.Length < 3)
            return false;

        if (PointInPolygon(circle.position, points))
            return true;

        float radiusSquared = circle.radius * circle.radius;
        for (int i = 0; i < points.Length; i++)
        {
            Vec2 a = points[i];
            Vec2 b = points[(i + 1) % points.Length];
            if ((ClosestPointOnSegment(circle.position, a, b) - circle.position).LengthSquared <= radiusSquared)
                return true;
        }

        return false;
    }

    private static bool PolygonPolygon(Collider2D a, Collider2D b)
    {
        Vec2[] ap = WorldPoints(a);
        Vec2[] bp = WorldPoints(b);
        return ap.Length >= 3 && bp.Length >= 3 && !HasSeparatingAxis(ap, bp) && !HasSeparatingAxis(bp, ap);
    }

    private static bool HasSeparatingAxis(Vec2[] a, Vec2[] b)
    {
        for (int i = 0; i < a.Length; i++)
        {
            Vec2 edge = a[(i + 1) % a.Length] - a[i];
            Vec2 axis = new Vec2(-edge.y, edge.x).Normalized;
            Project(a, axis, out float minA, out float maxA);
            Project(b, axis, out float minB, out float maxB);
            if (maxA < minB || maxB < minA)
                return true;
        }

        return false;
    }

    private static void Project(Vec2[] points, Vec2 axis, out float min, out float max)
    {
        min = max = Vec2.Dot(points[0], axis);
        for (int i = 1; i < points.Length; i++)
        {
            float value = Vec2.Dot(points[i], axis);
            min = MathF.Min(min, value);
            max = MathF.Max(max, value);
        }
    }

    private static Collider2D ToPolygon(Collider2D collider)
    {
        if (collider.shape == ColliderShape2D.Polygon)
            return collider;

        if (collider.shape == ColliderShape2D.Box)
            return Collider2D.Polygon(collider.position, BoxPoints(collider.size), collider.layer);

        return Collider2D.Polygon(collider.position, CirclePoints(collider.radius, 16), collider.layer);
    }

    private static Vec2[] WorldPoints(Collider2D collider)
    {
        IReadOnlyList<Vec2> source = collider.shape == ColliderShape2D.Box
            ? BoxPoints(collider.size)
            : collider.shape == ColliderShape2D.Circle
                ? CirclePoints(collider.radius, 16)
                : collider.points;

        Vec2[] points = new Vec2[source.Count];
        for (int i = 0; i < source.Count; i++)
            points[i] = collider.position + source[i];
        return points;
    }

    private static Vec2[] BoxPoints(Vec2 size)
    {
        Vec2 half = size * 0.5f;
        return [new Vec2(-half.x, -half.y), new Vec2(half.x, -half.y), new Vec2(half.x, half.y), new Vec2(-half.x, half.y)];
    }

    private static Vec2[] CirclePoints(float radius, int segments)
    {
        Vec2[] points = new Vec2[segments];
        for (int i = 0; i < segments; i++)
        {
            float angle = (i / (float)segments) * MathF.PI * 2.0f;
            points[i] = new Vec2(MathF.Cos(angle) * radius, MathF.Sin(angle) * radius);
        }
        return points;
    }

    private static Vec2 ClosestPointOnSegment(Vec2 point, Vec2 a, Vec2 b)
    {
        Vec2 ab = b - a;
        float lengthSquared = ab.LengthSquared;
        if (lengthSquared <= Epsilon)
            return a;

        float t = System.Math.Clamp(Vec2.Dot(point - a, ab) / lengthSquared, 0.0f, 1.0f);
        return a + (ab * t);
    }

    private static bool PointInPolygon(Vec2 point, Vec2[] polygon)
    {
        bool inside = false;
        for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
        {
            if (((polygon[i].y > point.y) != (polygon[j].y > point.y)) &&
                point.x < ((polygon[j].x - polygon[i].x) * (point.y - polygon[i].y) / (polygon[j].y - polygon[i].y)) + polygon[i].x)
            {
                inside = !inside;
            }
        }

        return inside;
    }

    private static HashSet<CollisionLayer> BuildLayerFilter(int[] layers)
    {
        if (layers.Length == 0)
            return [.. Enum.GetValues<CollisionLayer>()];

        HashSet<CollisionLayer> layerFilter = [];
        foreach (int layer in layers)
        {
            if (Enum.IsDefined(typeof(CollisionLayer), layer))
                layerFilter.Add((CollisionLayer)layer);
        }

        return layerFilter;
    }

    private static bool TryRaycastCollider(Vec2 start, Vec2 end, Collider2D collider, out RaycastHit2D hit)
    {
        return collider.shape switch
        {
            ColliderShape2D.Circle => TryRaycastCircle(start, end, collider, out hit),
            ColliderShape2D.Polygon => TryRaycastPolygon(start, end, collider, out hit),
            _ => TryRaycastBox(start, end, collider, out hit)
        };
    }

    private static bool TryRaycastPolygon(Vec2 start, Vec2 end, Collider2D collider, out RaycastHit2D hit)
    {
        Vec2[] points = WorldPoints(collider);
        if (points.Length < 3)
        {
            hit = default;
            return false;
        }

        Vec2 direction = end - start;
        float segmentLength = direction.Length;
        if (segmentLength <= Epsilon)
        {
            if (!PointInPolygon(start, points))
            {
                hit = default;
                return false;
            }

            hit = new RaycastHit2D(collider, start, Vec2.Zero, 0.0f);
            return true;
        }

        float bestT = float.PositiveInfinity;
        Vec2 bestNormal = Vec2.Zero;
        for (int i = 0; i < points.Length; i++)
        {
            Vec2 a = points[i];
            Vec2 b = points[(i + 1) % points.Length];
            if (TrySegmentIntersection(start, end, a, b, out float t))
            {
                if (t < bestT)
                {
                    Vec2 edge = b - a;
                    bestT = t;
                    bestNormal = new Vec2(-edge.y, edge.x).Normalized;
                }
            }
        }

        if (!float.IsFinite(bestT))
        {
            hit = default;
            return false;
        }

        Vec2 hitPoint = start + (direction * bestT);
        hit = new RaycastHit2D(collider, hitPoint, bestNormal, bestT * segmentLength);
        return true;
    }

    private static bool TrySegmentIntersection(Vec2 p, Vec2 p2, Vec2 q, Vec2 q2, out float t)
    {
        t = 0.0f;
        Vec2 r = p2 - p;
        Vec2 s = q2 - q;
        float denominator = Cross(r, s);
        if (MathF.Abs(denominator) <= Epsilon)
            return false;

        Vec2 qp = q - p;
        t = Cross(qp, s) / denominator;
        float u = Cross(qp, r) / denominator;
        return t >= 0.0f && t <= 1.0f && u >= 0.0f && u <= 1.0f;
    }

    private static float Cross(Vec2 a, Vec2 b) => (a.x * b.y) - (a.y * b.x);

    private static bool TryRaycastBox(Vec2 start, Vec2 end, Collider2D collider, out RaycastHit2D hit)
    {
        Bounds2D bounds = collider.Bounds;
        Vec2 direction = end - start;
        float segmentLength = direction.Length;

        if (segmentLength <= Epsilon)
        {
            if (!bounds.Contains(start))
            {
                hit = default;
                return false;
            }

            hit = new RaycastHit2D(collider, start, Vec2.Zero, 0.0f);
            return true;
        }

        float tMin = 0.0f;
        float tMax = 1.0f;
        Vec2 normal = Vec2.Zero;

        if (!ClipAxis(start.x, direction.x, bounds.Min.x, bounds.Max.x, Vec2.Left, Vec2.Right, ref tMin, ref tMax, ref normal) ||
            !ClipAxis(start.y, direction.y, bounds.Min.y, bounds.Max.y, Vec2.Down, Vec2.Up, ref tMin, ref tMax, ref normal))
        {
            hit = default;
            return false;
        }

        Vec2 hitPoint = start + (direction * tMin);
        hit = new RaycastHit2D(collider, hitPoint, normal, tMin * segmentLength);
        return true;
    }

    private static bool ClipAxis(
        float start,
        float direction,
        float min,
        float max,
        Vec2 minNormal,
        Vec2 maxNormal,
        ref float tMin,
        ref float tMax,
        ref Vec2 normal)
    {
        if (MathF.Abs(direction) <= Epsilon)
            return start >= min && start <= max;

        float invDirection = 1.0f / direction;
        float t1 = (min - start) * invDirection;
        float t2 = (max - start) * invDirection;
        Vec2 axisNormal = minNormal;

        if (t1 > t2)
        {
            (t1, t2) = (t2, t1);
            axisNormal = maxNormal;
        }

        if (t1 > tMin)
        {
            tMin = t1;
            normal = axisNormal;
        }

        tMax = MathF.Min(tMax, t2);
        return tMin <= tMax;
    }

    private static bool TryRaycastCircle(Vec2 start, Vec2 end, Collider2D collider, out RaycastHit2D hit)
    {
        Vec2 direction = end - start;
        float segmentLength = direction.Length;

        if (segmentLength <= Epsilon)
        {
            Vec2 toPoint = start - collider.position;
            if (toPoint.LengthSquared > collider.radius * collider.radius)
            {
                hit = default;
                return false;
            }

            hit = new RaycastHit2D(collider, start, toPoint.Normalized, 0.0f);
            return true;
        }

        Vec2 toStart = start - collider.position;
        float a = Vec2.Dot(direction, direction);
        float b = 2.0f * Vec2.Dot(toStart, direction);
        float c = Vec2.Dot(toStart, toStart) - (collider.radius * collider.radius);
        float discriminant = (b * b) - (4.0f * a * c);

        if (discriminant < 0.0f)
        {
            hit = default;
            return false;
        }

        float sqrtDiscriminant = MathF.Sqrt(discriminant);
        float t = (-b - sqrtDiscriminant) / (2.0f * a);

        if (t < 0.0f || t > 1.0f)
        {
            t = (-b + sqrtDiscriminant) / (2.0f * a);
            if (t < 0.0f || t > 1.0f)
            {
                hit = default;
                return false;
            }
        }

        Vec2 hitPoint = start + (direction * t);
        hit = new RaycastHit2D(collider, hitPoint, (hitPoint - collider.position).Normalized, t * segmentLength);
        return true;
    }
}
