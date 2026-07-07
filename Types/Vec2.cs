namespace FoxEngine.Types
{
    public struct Vec2(float x, float y)
    {
        public float x = x;
        public float y = y;

        public float X
        {
            readonly get => x;
            set => x = value;
        }

        public float Y
        {
            readonly get => y;
            set => y = value;
        }

        public readonly float LengthSquared => (x * x) + (y * y);
        public readonly float Length => MathF.Sqrt(LengthSquared);
        public readonly Vec2 Normalized => Length > 0.0f ? this / Length : Zero;

        public static Vec2 Zero => new(0.0f, 0.0f);
        public static Vec2 One => new(1.0f, 1.0f);
        public static Vec2 Up => new(0.0f, 1.0f);
        public static Vec2 Down => new(0.0f, -1.0f);
        public static Vec2 Left => new(-1.0f, 0.0f);
        public static Vec2 Right => new(1.0f, 0.0f);

        public Vec2(float value) : this(value, value) { }

        public readonly Vec2 Normalize()
        {
            return Normalized;
        }

        public static float Dot(Vec2 a, Vec2 b)
        {
            return (a.x * b.x) + (a.y * b.y);
        }

        public static Vec2 operator +(Vec2 value)
        {
            return value;
        }

        public static Vec2 operator -(Vec2 value)
        {
            return new Vec2(-value.x, -value.y);
        }

        public static Vec2 operator +(Vec2 left, Vec2 right)
        {
            return new Vec2(left.x + right.x, left.y + right.y);
        }

        public static Vec2 operator -(Vec2 left, Vec2 right)
        {
            return new Vec2(left.x - right.x, left.y - right.y);
        }

        public static Vec2 operator *(Vec2 left, Vec2 right)
        {
            return new Vec2(left.x * right.x, left.y * right.y);
        }

        public static Vec2 operator *(Vec2 value, float scalar)
        {
            return new Vec2(value.x * scalar, value.y * scalar);
        }

        public static Vec2 operator *(float scalar, Vec2 value)
        {
            return value * scalar;
        }

        public static Vec2 operator /(Vec2 left, Vec2 right)
        {
            return new Vec2(left.x / right.x, left.y / right.y);
        }

        public static Vec2 operator /(Vec2 value, float scalar)
        {
            return new Vec2(value.x / scalar, value.y / scalar);
        }

        public static implicit operator Vec2(Vec3 value)
        {
            return new Vec2(value.x, value.y);
        }

        public static implicit operator Vec2(Vec4 value)
        {
            return new Vec2(value.x, value.y);
        }

        public static implicit operator float(Vec2 value)
        {
            return value.Length;
        }
    }
}
