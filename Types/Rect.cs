using System;

namespace FoxEngine.Types
{
    public enum RectOrigin
    {
        Center,
        UpperLeft,
        UpperRight,
        LowerLeft,
        LowerRight
    }

    public struct Rect(Vec2 position, Vec2 size)
    {
        public Vec2 position = position;
        public Vec2 size = size;

        public Vec2 Position
        {
            readonly get => position;
            set => position = value;
        }

        public Vec2 Size
        {
            readonly get => size;
            set => size = value;
        }

        public float X
        {
            readonly get => position.x;
            set => position.x = value;
        }

        public float Y
        {
            readonly get => position.y;
            set => position.y = value;
        }

        public float Width
        {
            readonly get => size.x;
            set => size.x = value;
        }

        public float Height
        {
            readonly get => size.y;
            set => size.y = value;
        }

        public readonly float Left => MathF.Min(position.x, position.x + size.x);
        public readonly float Right => MathF.Max(position.x, position.x + size.x);
        public readonly float Bottom => MathF.Min(position.y, position.y + size.y);
        public readonly float Top => MathF.Max(position.y, position.y + size.y);
        public readonly Vec2 Min => new(Left, Bottom);
        public readonly Vec2 Max => new(Right, Top);
        public readonly Vec2 Center => (Min + Max) * 0.5f;
        public readonly Vec2 Extents => (Max - Min) * 0.5f;
        public readonly float Area => MathF.Abs(size.x * size.y);
        public readonly bool IsEmpty => size.x == 0.0f || size.y == 0.0f;

        public readonly Vec2 UpperLeft => new(Left, Top);
        public readonly Vec2 UpperRight => new(Right, Top);
        public readonly Vec2 LowerLeft => new(Left, Bottom);
        public readonly Vec2 LowerRight => new(Right, Bottom);

        public Rect(float x, float y, float width, float height)
            : this(new Vec2(x, y), new Vec2(width, height))
        { }

        public Rect(RectOrigin originMode, Vec2 origin, float width, float height)
            : this(GetPosition(originMode, origin, width, height), new Vec2(width, height))
        { }

        public Rect(Vec2 upperLeft, Vec2 upperRight, Vec2 lowerLeft, Vec2 lowerRight)
            : this(
                new Vec2(
                    Min4(upperLeft.x, upperRight.x, lowerLeft.x, lowerRight.x),
                    Min4(upperLeft.y, upperRight.y, lowerLeft.y, lowerRight.y)),
                new Vec2(
                    Max4(upperLeft.x, upperRight.x, lowerLeft.x, lowerRight.x) -
                    Min4(upperLeft.x, upperRight.x, lowerLeft.x, lowerRight.x),
                    Max4(upperLeft.y, upperRight.y, lowerLeft.y, lowerRight.y) -
                    Min4(upperLeft.y, upperRight.y, lowerLeft.y, lowerRight.y)))
        { }

        public static Rect Zero => new(Vec2.Zero, Vec2.Zero);

        public static Rect FromMinMax(Vec2 min, Vec2 max)
        {
            return new Rect(min, max - min);
        }

        public static Rect FromCenterSize(Vec2 center, Vec2 size)
        {
            return new Rect(center - (size * 0.5f), size);
        }

        public readonly bool Contains(Vec2 point)
        {
            return point.x >= Left &&
                   point.x <= Right &&
                   point.y >= Bottom &&
                   point.y <= Top;
        }

        public readonly bool Contains(Rect rect)
        {
            return rect.Left >= Left &&
                   rect.Right <= Right &&
                   rect.Bottom >= Bottom &&
                   rect.Top <= Top;
        }

        public readonly bool Intersects(Rect rect)
        {
            return Left <= rect.Right &&
                   Right >= rect.Left &&
                   Bottom <= rect.Top &&
                   Top >= rect.Bottom;
        }

        public readonly Rect Intersection(Rect rect)
        {
            if (!Intersects(rect))
                return Zero;

            return FromMinMax(
                new Vec2(MathF.Max(Left, rect.Left), MathF.Max(Bottom, rect.Bottom)),
                new Vec2(MathF.Min(Right, rect.Right), MathF.Min(Top, rect.Top)));
        }

        public readonly Rect Union(Rect rect)
        {
            return FromMinMax(
                new Vec2(MathF.Min(Left, rect.Left), MathF.Min(Bottom, rect.Bottom)),
                new Vec2(MathF.Max(Right, rect.Right), MathF.Max(Top, rect.Top)));
        }

        public readonly Rect Expand(float amount)
        {
            Vec2 offset = new(amount);
            return FromMinMax(Min - offset, Max + offset);
        }

        public readonly Rect Expand(Vec2 amount)
        {
            return FromMinMax(Min - amount, Max + amount);
        }

        public readonly Rect Encapsulate(Vec2 point)
        {
            return FromMinMax(
                new Vec2(MathF.Min(Left, point.x), MathF.Min(Bottom, point.y)),
                new Vec2(MathF.Max(Right, point.x), MathF.Max(Top, point.y)));
        }

        public readonly (Vec2 upperLeft, Vec2 upperRight, Vec2 lowerLeft, Vec2 lowerRight) Points()
        {
            return (UpperLeft, UpperRight, LowerLeft, LowerRight);
        }

        public static Rect operator +(Rect rect, Vec2 offset)
        {
            return new Rect(rect.position + offset, rect.size);
        }

        public static Rect operator -(Rect rect, Vec2 offset)
        {
            return new Rect(rect.position - offset, rect.size);
        }

        public static Rect operator *(Rect rect, float scalar)
        {
            return new Rect(rect.position * scalar, rect.size * scalar);
        }

        public static Rect operator /(Rect rect, float scalar)
        {
            return new Rect(rect.position / scalar, rect.size / scalar);
        }

        private static Vec2 GetPosition(RectOrigin originMode, Vec2 origin, float width, float height)
        {
            return originMode switch
            {
                RectOrigin.Center => origin - (new Vec2(width, height) * 0.5f),
                RectOrigin.UpperLeft => origin + (Vec2.Down * height),
                RectOrigin.UpperRight => origin + (Vec2.Left * width) + (Vec2.Down * height),
                RectOrigin.LowerLeft => origin,
                RectOrigin.LowerRight => origin + (Vec2.Left * width),
                _ => origin
            };
        }

        private static float Min4(float a, float b, float c, float d)
        {
            return MathF.Min(MathF.Min(a, b), MathF.Min(c, d));
        }

        private static float Max4(float a, float b, float c, float d)
        {
            return MathF.Max(MathF.Max(a, b), MathF.Max(c, d));
        }
    }
}
