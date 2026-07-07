using System;

namespace FoxEngine.Types
{
    public struct Bounds3D(Vec3 center, Vec3 size)
    {
        public Vec3 center = center;
        public Vec3 size = size;

        public Vec3 Center
        {
            readonly get => center;
            set => center = value;
        }

        public Vec3 Size
        {
            readonly get => size;
            set => size = value;
        }

        public Vec3 Extents
        {
            readonly get => size * 0.5f;
            set => size = value * 2.0f;
        }

        public readonly Vec3 Min => center - Extents;
        public readonly Vec3 Max => center + Extents;
        public readonly float Width => MathF.Abs(size.x);
        public readonly float Height => MathF.Abs(size.y);
        public readonly float Depth => MathF.Abs(size.z);
        public readonly float Volume => Width * Height * Depth;
        public readonly bool IsEmpty => size.x == 0.0f || size.y == 0.0f || size.z == 0.0f;

        public static Bounds3D Zero => new(Vec3.Zero, Vec3.Zero);

        public static Bounds3D FromMinMax(Vec3 min, Vec3 max)
        {
            return new Bounds3D((min + max) * 0.5f, max - min);
        }

        public readonly bool Contains(Vec3 point)
        {
            Vec3 min = Min;
            Vec3 max = Max;

            return point.x >= min.x &&
                   point.x <= max.x &&
                   point.y >= min.y &&
                   point.y <= max.y &&
                   point.z >= min.z &&
                   point.z <= max.z;
        }

        public readonly bool Contains(Bounds3D bounds)
        {
            Vec3 min = Min;
            Vec3 max = Max;
            Vec3 otherMin = bounds.Min;
            Vec3 otherMax = bounds.Max;

            return otherMin.x >= min.x &&
                   otherMax.x <= max.x &&
                   otherMin.y >= min.y &&
                   otherMax.y <= max.y &&
                   otherMin.z >= min.z &&
                   otherMax.z <= max.z;
        }

        public readonly bool Intersects(Bounds3D bounds)
        {
            Vec3 min = Min;
            Vec3 max = Max;
            Vec3 otherMin = bounds.Min;
            Vec3 otherMax = bounds.Max;

            return min.x <= otherMax.x &&
                   max.x >= otherMin.x &&
                   min.y <= otherMax.y &&
                   max.y >= otherMin.y &&
                   min.z <= otherMax.z &&
                   max.z >= otherMin.z;
        }

        public readonly Bounds3D Intersection(Bounds3D bounds)
        {
            if (!Intersects(bounds))
                return Zero;

            Vec3 min = Min;
            Vec3 max = Max;
            Vec3 otherMin = bounds.Min;
            Vec3 otherMax = bounds.Max;

            return FromMinMax(
                new Vec3(
                    MathF.Max(min.x, otherMin.x),
                    MathF.Max(min.y, otherMin.y),
                    MathF.Max(min.z, otherMin.z)),
                new Vec3(
                    MathF.Min(max.x, otherMax.x),
                    MathF.Min(max.y, otherMax.y),
                    MathF.Min(max.z, otherMax.z)));
        }

        public readonly Bounds3D Union(Bounds3D bounds)
        {
            Vec3 min = Min;
            Vec3 max = Max;
            Vec3 otherMin = bounds.Min;
            Vec3 otherMax = bounds.Max;

            return FromMinMax(
                new Vec3(
                    MathF.Min(min.x, otherMin.x),
                    MathF.Min(min.y, otherMin.y),
                    MathF.Min(min.z, otherMin.z)),
                new Vec3(
                    MathF.Max(max.x, otherMax.x),
                    MathF.Max(max.y, otherMax.y),
                    MathF.Max(max.z, otherMax.z)));
        }

        public readonly Bounds3D Expand(float amount)
        {
            return Expand(new Vec3(amount));
        }

        public readonly Bounds3D Expand(Vec3 amount)
        {
            return FromMinMax(Min - amount, Max + amount);
        }

        public readonly Bounds3D Encapsulate(Vec3 point)
        {
            Vec3 min = Min;
            Vec3 max = Max;

            return FromMinMax(
                new Vec3(
                    MathF.Min(min.x, point.x),
                    MathF.Min(min.y, point.y),
                    MathF.Min(min.z, point.z)),
                new Vec3(
                    MathF.Max(max.x, point.x),
                    MathF.Max(max.y, point.y),
                    MathF.Max(max.z, point.z)));
        }

        public readonly Bounds3D Encapsulate(Bounds3D bounds)
        {
            return Union(bounds);
        }

        public static Bounds3D operator +(Bounds3D bounds, Vec3 offset)
        {
            return new Bounds3D(bounds.center + offset, bounds.size);
        }

        public static Bounds3D operator -(Bounds3D bounds, Vec3 offset)
        {
            return new Bounds3D(bounds.center - offset, bounds.size);
        }
    }
}
