using System;

namespace FoxEngine.Types
{
    public struct Vec4(float x, float y, float z, float w)
    {
        public float x = x;
        public float y = y;
        public float z = z;
        public float w = w;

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

        public float W
        {
            readonly get => w;
            set => w = value;
        }

        public readonly float LengthSquared => (x * x) + (y * y) + (z * z) + (w * w);
        public readonly float Length => MathF.Sqrt(LengthSquared);
        public readonly Vec4 Normalized => Length > 0.0f ? this / Length : Zero;

        public static Vec4 Zero => new(0.0f, 0.0f, 0.0f, 0.0f);
        public static Vec4 One => new(1.0f, 1.0f, 1.0f, 1.0f);

        public Vec4(float value) : this(value, value, value, value) { }

        public readonly Vec4 Normalize()
        {
            return Normalized;
        }

        public static float Dot(Vec4 a, Vec4 b)
        {
            return (a.x * b.x) + (a.y * b.y) + (a.z * b.z) + (a.w * b.w);
        }

        public static Vec4 operator +(Vec4 value)
        {
            return value;
        }

        public static Vec4 operator -(Vec4 value)
        {
            return new Vec4(-value.x, -value.y, -value.z, -value.w);
        }

        public static Vec4 operator +(Vec4 left, Vec4 right)
        {
            return new Vec4(left.x + right.x, left.y + right.y, left.z + right.z, left.w + right.w);
        }

        public static Vec4 operator -(Vec4 left, Vec4 right)
        {
            return new Vec4(left.x - right.x, left.y - right.y, left.z - right.z, left.w - right.w);
        }

        public static Vec4 operator *(Vec4 left, Vec4 right)
        {
            return new Vec4(left.x * right.x, left.y * right.y, left.z * right.z, left.w * right.w);
        }

        public static Vec4 operator *(Vec4 value, float scalar)
        {
            return new Vec4(value.x * scalar, value.y * scalar, value.z * scalar, value.w * scalar);
        }

        public static Vec4 operator *(float scalar, Vec4 value)
        {
            return value * scalar;
        }

        public static Vec4 operator /(Vec4 left, Vec4 right)
        {
            return new Vec4(left.x / right.x, left.y / right.y, left.z / right.z, left.w / right.w);
        }

        public static Vec4 operator /(Vec4 value, float scalar)
        {
            return new Vec4(value.x / scalar, value.y / scalar, value.z / scalar, value.w / scalar);
        }

        public static implicit operator Vec4(Vec2 value)
        {
            return new Vec4(value.x, value.y, 0.0f, 0.0f);
        }

        public static implicit operator Vec4(Vec3 value)
        {
            return new Vec4(value.x, value.y, value.z, 0.0f);
        }

        public static implicit operator Vec4(Quat value)
        {
            return new Vec4(value.x, value.y, value.z, value.w);
        }

        public static implicit operator float(Vec4 value)
        {
            return value.Length;
        }
    }
}
