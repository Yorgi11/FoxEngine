using System;

namespace FoxEngine.Types
{
    public struct Quat(float x, float y, float z, float w)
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
        public readonly Quat Normalized => Length > 0.0f ? this / Length : Identity;
        public readonly Quat Conjugate => new(-x, -y, -z, w);
        public readonly Quat Inverse => LengthSquared > 0.0f ? Conjugate / LengthSquared : Identity;

        public static Quat Zero => new(0.0f, 0.0f, 0.0f, 0.0f);
        public static Quat Identity => new(0.0f, 0.0f, 0.0f, 1.0f);

        public readonly Quat Normalize()
        {
            return Normalized;
        }

        public readonly Vec3 Rotate(Vec3 vector)
        {
            Quat rotated = this * new Quat(vector.x, vector.y, vector.z, 0.0f) * Inverse;
            return new Vec3(rotated.x, rotated.y, rotated.z);
        }

        public static float Dot(Quat a, Quat b)
        {
            return (a.x * b.x) + (a.y * b.y) + (a.z * b.z) + (a.w * b.w);
        }

        public static Quat FromAxisAngle(Vec3 axis, float radians)
        {
            Vec3 normalizedAxis = axis.Normalized;

            if (normalizedAxis.LengthSquared == 0.0f)
                return Identity;

            float halfAngle = radians * 0.5f;
            float sin = MathF.Sin(halfAngle);

            return new Quat(
                normalizedAxis.x * sin,
                normalizedAxis.y * sin,
                normalizedAxis.z * sin,
                MathF.Cos(halfAngle)).Normalized;
        }

        public static Quat AngleAxis(float radians, Vec3 axis)
        {
            return FromAxisAngle(axis, radians);
        }

        public static Quat FromEuler(float pitch, float yaw, float roll)
        {
            float halfPitch = pitch * 0.5f;
            float halfYaw = yaw * 0.5f;
            float halfRoll = roll * 0.5f;

            float sinPitch = MathF.Sin(halfPitch);
            float cosPitch = MathF.Cos(halfPitch);
            float sinYaw = MathF.Sin(halfYaw);
            float cosYaw = MathF.Cos(halfYaw);
            float sinRoll = MathF.Sin(halfRoll);
            float cosRoll = MathF.Cos(halfRoll);

            return new Quat(
                (sinPitch * cosYaw * cosRoll) + (cosPitch * sinYaw * sinRoll),
                (cosPitch * sinYaw * cosRoll) - (sinPitch * cosYaw * sinRoll),
                (cosPitch * cosYaw * sinRoll) + (sinPitch * sinYaw * cosRoll),
                (cosPitch * cosYaw * cosRoll) - (sinPitch * sinYaw * sinRoll)).Normalized;
        }

        public static Quat operator +(Quat value)
        {
            return value;
        }

        public static Quat operator -(Quat value)
        {
            return new Quat(-value.x, -value.y, -value.z, -value.w);
        }

        public static Quat operator +(Quat left, Quat right)
        {
            return new Quat(left.x + right.x, left.y + right.y, left.z + right.z, left.w + right.w);
        }

        public static Quat operator -(Quat left, Quat right)
        {
            return new Quat(left.x - right.x, left.y - right.y, left.z - right.z, left.w - right.w);
        }

        public static Quat operator *(Quat value, float scalar)
        {
            return new Quat(value.x * scalar, value.y * scalar, value.z * scalar, value.w * scalar);
        }

        public static Quat operator *(float scalar, Quat value)
        {
            return value * scalar;
        }

        public static Quat operator *(Quat left, Quat right)
        {
            return new Quat(
                (left.w * right.x) + (left.x * right.w) + (left.y * right.z) - (left.z * right.y),
                (left.w * right.y) - (left.x * right.z) + (left.y * right.w) + (left.z * right.x),
                (left.w * right.z) + (left.x * right.y) - (left.y * right.x) + (left.z * right.w),
                (left.w * right.w) - (left.x * right.x) - (left.y * right.y) - (left.z * right.z));
        }

        public static Quat operator /(Quat value, float scalar)
        {
            return new Quat(value.x / scalar, value.y / scalar, value.z / scalar, value.w / scalar);
        }

        public static Quat operator /(Quat left, Quat right)
        {
            return left * right.Inverse;
        }

        public static Vec3 operator *(Quat rotation, Vec3 vector)
        {
            return rotation.Rotate(vector);
        }

        public static implicit operator Quat(Vec4 value)
        {
            return new Quat(value.x, value.y, value.z, value.w);
        }

    }
}
