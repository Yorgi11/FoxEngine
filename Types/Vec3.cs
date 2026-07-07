using System;

namespace FoxEngine.Types
{
    public struct Vec3(float x, float y, float z)
    {
        public float x = x;
        public float y = y;
        public float z = z;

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

        public float Z
        {
            readonly get => z;
            set => z = value;
        }

        public readonly float LengthSquared => (x * x) + (y * y) + (z * z);
        public readonly float Length => MathF.Sqrt(LengthSquared);
        public readonly Vec3 Normalized => Length > 0.0f ? this / Length : Zero;

        public static Vec3 Zero => new(0.0f, 0.0f, 0.0f);
        public static Vec3 One => new(1.0f, 1.0f, 1.0f);
        public static Vec3 Up => new(0.0f, 1.0f, 0.0f);
        public static Vec3 Down => new(0.0f, -1.0f, 0.0f);
        public static Vec3 Left => new(-1.0f, 0.0f, 0.0f);
        public static Vec3 Right => new(1.0f, 0.0f, 0.0f);
        public static Vec3 Forward => new(0.0f, 0.0f, 1.0f);
        public static Vec3 Back => new(0.0f, 0.0f, -1.0f);

        public Vec3(float value) : this(value, value, value) { }

        public readonly Vec3 Normalize()
        {
            return Normalized;
        }

        public static float Dot(Vec3 a, Vec3 b)
        {
            return (a.x * b.x) + (a.y * b.y) + (a.z * b.z);
        }

        public static Vec3 Cross(Vec3 a, Vec3 b)
        {
            return new Vec3(
                (a.y * b.z) - (a.z * b.y),
                (a.z * b.x) - (a.x * b.z),
                (a.x * b.y) - (a.y * b.x));
        }

        public static Vec3 operator +(Vec3 value)
        {
            return value;
        }

        public static Vec3 operator -(Vec3 value)
        {
            return new Vec3(-value.x, -value.y, -value.z);
        }

        public static Vec3 operator +(Vec3 left, Vec3 right)
        {
            return new Vec3(left.x + right.x, left.y + right.y, left.z + right.z);
        }

        public static Vec3 operator -(Vec3 left, Vec3 right)
        {
            return new Vec3(left.x - right.x, left.y - right.y, left.z - right.z);
        }

        public static Vec3 operator *(Vec3 left, Vec3 right)
        {
            return new Vec3(left.x * right.x, left.y * right.y, left.z * right.z);
        }

        public static Vec3 operator *(Vec3 value, float scalar)
        {
            return new Vec3(value.x * scalar, value.y * scalar, value.z * scalar);
        }

        public static Vec3 operator *(float scalar, Vec3 value)
        {
            return value * scalar;
        }

        public static Vec3 operator /(Vec3 left, Vec3 right)
        {
            return new Vec3(left.x / right.x, left.y / right.y, left.z / right.z);
        }

        public static Vec3 operator /(Vec3 value, float scalar)
        {
            return new Vec3(value.x / scalar, value.y / scalar, value.z / scalar);
        }

        public static implicit operator Vec3(Vec2 value)
        {
            return new Vec3(value.x, value.y, 0.0f);
        }

        public static implicit operator Vec3(Vec4 value)
        {
            return new Vec3(value.x, value.y, value.z);
        }

        public static implicit operator float(Vec3 value)
        {
            return value.Length;
        }
    }
}
