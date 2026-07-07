namespace FoxEngine.Types
{
    public struct Bounds2D(Rect rect)
    {
        public Rect rect = rect;

        public Rect Rect
        {
            readonly get => rect;
            set => rect = value;
        }

        public Vec2 Center
        {
            readonly get => rect.Center;
            set => rect = Rect.FromCenterSize(value, rect.Max - rect.Min);
        }

        public Vec2 Size
        {
            readonly get => rect.Max - rect.Min;
            set => rect = Rect.FromCenterSize(rect.Center, value);
        }

        public Vec2 Extents
        {
            readonly get => rect.Extents;
            set => Size = value * 2.0f;
        }

        public readonly Vec2 Min => rect.Min;
        public readonly Vec2 Max => rect.Max;
        public readonly float Width => rect.Right - rect.Left;
        public readonly float Height => rect.Top - rect.Bottom;
        public readonly float Area => rect.Area;
        public readonly bool IsEmpty => rect.IsEmpty;

        public static Bounds2D Zero => new(Rect.Zero);

        public Bounds2D(Vec2 center, Vec2 size)
            : this(Rect.FromCenterSize(center, size))
        { }

        public static Bounds2D FromMinMax(Vec2 min, Vec2 max)
        {
            return new Bounds2D(Rect.FromMinMax(min, max));
        }

        public static Bounds2D FromRect(Rect rect)
        {
            return new Bounds2D(rect);
        }

        public readonly bool Contains(Vec2 point)
        {
            return rect.Contains(point);
        }

        public readonly bool Contains(Bounds2D bounds)
        {
            return rect.Contains(bounds.rect);
        }

        public readonly bool Intersects(Bounds2D bounds)
        {
            return rect.Intersects(bounds.rect);
        }

        public readonly Bounds2D Intersection(Bounds2D bounds)
        {
            return new Bounds2D(rect.Intersection(bounds.rect));
        }

        public readonly Bounds2D Union(Bounds2D bounds)
        {
            return new Bounds2D(rect.Union(bounds.rect));
        }

        public readonly Bounds2D Expand(float amount)
        {
            return new Bounds2D(rect.Expand(amount));
        }

        public readonly Bounds2D Expand(Vec2 amount)
        {
            return new Bounds2D(rect.Expand(amount));
        }

        public readonly Bounds2D Encapsulate(Vec2 point)
        {
            return new Bounds2D(rect.Encapsulate(point));
        }

        public readonly Bounds2D Encapsulate(Bounds2D bounds)
        {
            return Union(bounds);
        }

        public static Bounds2D operator +(Bounds2D bounds, Vec2 offset)
        {
            return new Bounds2D(bounds.rect + offset);
        }

        public static Bounds2D operator -(Bounds2D bounds, Vec2 offset)
        {
            return new Bounds2D(bounds.rect - offset);
        }
    }
}
