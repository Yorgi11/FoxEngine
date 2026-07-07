using System.Numerics;

namespace FoxEngine.Types
{
    public struct Mat4(
        float m00,
        float m01,
        float m02,
        float m03,
        float m10,
        float m11,
        float m12,
        float m13,
        float m20,
        float m21,
        float m22,
        float m23,
        float m30,
        float m31,
        float m32,
        float m33)
    {
        public float m00 = m00;
        public float m01 = m01;
        public float m02 = m02;
        public float m03 = m03;
        public float m10 = m10;
        public float m11 = m11;
        public float m12 = m12;
        public float m13 = m13;
        public float m20 = m20;
        public float m21 = m21;
        public float m22 = m22;
        public float m23 = m23;
        public float m30 = m30;
        public float m31 = m31;
        public float m32 = m32;
        public float m33 = m33;

        public float M00 { readonly get => m00; set => m00 = value; }
        public float M01 { readonly get => m01; set => m01 = value; }
        public float M02 { readonly get => m02; set => m02 = value; }
        public float M03 { readonly get => m03; set => m03 = value; }
        public float M10 { readonly get => m10; set => m10 = value; }
        public float M11 { readonly get => m11; set => m11 = value; }
        public float M12 { readonly get => m12; set => m12 = value; }
        public float M13 { readonly get => m13; set => m13 = value; }
        public float M20 { readonly get => m20; set => m20 = value; }
        public float M21 { readonly get => m21; set => m21 = value; }
        public float M22 { readonly get => m22; set => m22 = value; }
        public float M23 { readonly get => m23; set => m23 = value; }
        public float M30 { readonly get => m30; set => m30 = value; }
        public float M31 { readonly get => m31; set => m31 = value; }
        public float M32 { readonly get => m32; set => m32 = value; }
        public float M33 { readonly get => m33; set => m33 = value; }

        public readonly float Determinant => ToMatrix4x4().GetDeterminant();

        public readonly Mat4 Transposed => new(
            m00, m10, m20, m30,
            m01, m11, m21, m31,
            m02, m12, m22, m32,
            m03, m13, m23, m33);

        public readonly Mat4 Inverse
        {
            get
            {
                if (!Matrix4x4.Invert(ToMatrix4x4(), out Matrix4x4 inverse))
                    return Identity;

                return FromMatrix4x4(inverse);
            }
        }

        public static Mat4 Zero => new(
            0.0f, 0.0f, 0.0f, 0.0f,
            0.0f, 0.0f, 0.0f, 0.0f,
            0.0f, 0.0f, 0.0f, 0.0f,
            0.0f, 0.0f, 0.0f, 0.0f);

        public static Mat4 Identity => new(
            1.0f, 0.0f, 0.0f, 0.0f,
            0.0f, 1.0f, 0.0f, 0.0f,
            0.0f, 0.0f, 1.0f, 0.0f,
            0.0f, 0.0f, 0.0f, 1.0f);

        public Mat4(float value) : this(
            value, value, value, value,
            value, value, value, value,
            value, value, value, value,
            value, value, value, value)
        { }

        public Mat4(Vec4 row0, Vec4 row1, Vec4 row2, Vec4 row3) : this(
            row0.x, row0.y, row0.z, row0.w,
            row1.x, row1.y, row1.z, row1.w,
            row2.x, row2.y, row2.z, row2.w,
            row3.x, row3.y, row3.z, row3.w)
        { }

        public static Mat4 Translate(Vec3 translation)
        {
            return new Mat4(
                1.0f, 0.0f, 0.0f, translation.x,
                0.0f, 1.0f, 0.0f, translation.y,
                0.0f, 0.0f, 1.0f, translation.z,
                0.0f, 0.0f, 0.0f, 1.0f);
        }

        public static Mat4 Scale(Vec3 scale)
        {
            return new Mat4(
                scale.x, 0.0f, 0.0f, 0.0f,
                0.0f, scale.y, 0.0f, 0.0f,
                0.0f, 0.0f, scale.z, 0.0f,
                0.0f, 0.0f, 0.0f, 1.0f);
        }

        public static Mat4 Rotate(Quat rotation)
        {
            rotation = rotation.Normalized;

            float xx = rotation.x * rotation.x;
            float yy = rotation.y * rotation.y;
            float zz = rotation.z * rotation.z;
            float xy = rotation.x * rotation.y;
            float xz = rotation.x * rotation.z;
            float yz = rotation.y * rotation.z;
            float wx = rotation.w * rotation.x;
            float wy = rotation.w * rotation.y;
            float wz = rotation.w * rotation.z;

            return new Mat4(
                1.0f - (2.0f * (yy + zz)), 2.0f * (xy - wz), 2.0f * (xz + wy), 0.0f,
                2.0f * (xy + wz), 1.0f - (2.0f * (xx + zz)), 2.0f * (yz - wx), 0.0f,
                2.0f * (xz - wy), 2.0f * (yz + wx), 1.0f - (2.0f * (xx + yy)), 0.0f,
                0.0f, 0.0f, 0.0f, 1.0f);
        }

        public static Mat4 Trs(Vec3 translation, Quat rotation, Vec3 scale)
        {
            return Translate(translation) * Rotate(rotation) * Scale(scale);
        }

        public static Mat4 FromMatrix4x4(Matrix4x4 matrix)
        {
            return new Mat4(
                matrix.M11, matrix.M12, matrix.M13, matrix.M14,
                matrix.M21, matrix.M22, matrix.M23, matrix.M24,
                matrix.M31, matrix.M32, matrix.M33, matrix.M34,
                matrix.M41, matrix.M42, matrix.M43, matrix.M44);
        }

        public readonly Matrix4x4 ToMatrix4x4()
        {
            return new Matrix4x4(
                m00, m01, m02, m03,
                m10, m11, m12, m13,
                m20, m21, m22, m23,
                m30, m31, m32, m33);
        }

        public readonly Vec4 GetRow(int index)
        {
            return index switch
            {
                0 => new Vec4(m00, m01, m02, m03),
                1 => new Vec4(m10, m11, m12, m13),
                2 => new Vec4(m20, m21, m22, m23),
                3 => new Vec4(m30, m31, m32, m33),
                _ => Vec4.Zero
            };
        }

        public readonly Vec4 GetColumn(int index)
        {
            return index switch
            {
                0 => new Vec4(m00, m10, m20, m30),
                1 => new Vec4(m01, m11, m21, m31),
                2 => new Vec4(m02, m12, m22, m32),
                3 => new Vec4(m03, m13, m23, m33),
                _ => Vec4.Zero
            };
        }

        public static Mat4 operator +(Mat4 value) => value;

        public static Mat4 operator -(Mat4 value)
        {
            return value * -1.0f;
        }

        public static Mat4 operator +(Mat4 left, Mat4 right)
        {
            return new Mat4(
                left.m00 + right.m00, left.m01 + right.m01, left.m02 + right.m02, left.m03 + right.m03,
                left.m10 + right.m10, left.m11 + right.m11, left.m12 + right.m12, left.m13 + right.m13,
                left.m20 + right.m20, left.m21 + right.m21, left.m22 + right.m22, left.m23 + right.m23,
                left.m30 + right.m30, left.m31 + right.m31, left.m32 + right.m32, left.m33 + right.m33);
        }

        public static Mat4 operator -(Mat4 left, Mat4 right)
        {
            return new Mat4(
                left.m00 - right.m00, left.m01 - right.m01, left.m02 - right.m02, left.m03 - right.m03,
                left.m10 - right.m10, left.m11 - right.m11, left.m12 - right.m12, left.m13 - right.m13,
                left.m20 - right.m20, left.m21 - right.m21, left.m22 - right.m22, left.m23 - right.m23,
                left.m30 - right.m30, left.m31 - right.m31, left.m32 - right.m32, left.m33 - right.m33);
        }

        public static Mat4 operator *(Mat4 value, float scalar)
        {
            return new Mat4(
                value.m00 * scalar, value.m01 * scalar, value.m02 * scalar, value.m03 * scalar,
                value.m10 * scalar, value.m11 * scalar, value.m12 * scalar, value.m13 * scalar,
                value.m20 * scalar, value.m21 * scalar, value.m22 * scalar, value.m23 * scalar,
                value.m30 * scalar, value.m31 * scalar, value.m32 * scalar, value.m33 * scalar);
        }

        public static Mat4 operator *(float scalar, Mat4 value)
        {
            return value * scalar;
        }

        public static Mat4 operator /(Mat4 value, float scalar)
        {
            return value * (1.0f / scalar);
        }

        public static Vec4 operator *(Mat4 matrix, Vec4 vector)
        {
            return new Vec4(
                (matrix.m00 * vector.x) + (matrix.m01 * vector.y) + (matrix.m02 * vector.z) + (matrix.m03 * vector.w),
                (matrix.m10 * vector.x) + (matrix.m11 * vector.y) + (matrix.m12 * vector.z) + (matrix.m13 * vector.w),
                (matrix.m20 * vector.x) + (matrix.m21 * vector.y) + (matrix.m22 * vector.z) + (matrix.m23 * vector.w),
                (matrix.m30 * vector.x) + (matrix.m31 * vector.y) + (matrix.m32 * vector.z) + (matrix.m33 * vector.w));
        }

        public static Mat4 operator *(Mat4 left, Mat4 right)
        {
            return new Mat4(
                (left.m00 * right.m00) + (left.m01 * right.m10) + (left.m02 * right.m20) + (left.m03 * right.m30),
                (left.m00 * right.m01) + (left.m01 * right.m11) + (left.m02 * right.m21) + (left.m03 * right.m31),
                (left.m00 * right.m02) + (left.m01 * right.m12) + (left.m02 * right.m22) + (left.m03 * right.m32),
                (left.m00 * right.m03) + (left.m01 * right.m13) + (left.m02 * right.m23) + (left.m03 * right.m33),
                (left.m10 * right.m00) + (left.m11 * right.m10) + (left.m12 * right.m20) + (left.m13 * right.m30),
                (left.m10 * right.m01) + (left.m11 * right.m11) + (left.m12 * right.m21) + (left.m13 * right.m31),
                (left.m10 * right.m02) + (left.m11 * right.m12) + (left.m12 * right.m22) + (left.m13 * right.m32),
                (left.m10 * right.m03) + (left.m11 * right.m13) + (left.m12 * right.m23) + (left.m13 * right.m33),
                (left.m20 * right.m00) + (left.m21 * right.m10) + (left.m22 * right.m20) + (left.m23 * right.m30),
                (left.m20 * right.m01) + (left.m21 * right.m11) + (left.m22 * right.m21) + (left.m23 * right.m31),
                (left.m20 * right.m02) + (left.m21 * right.m12) + (left.m22 * right.m22) + (left.m23 * right.m32),
                (left.m20 * right.m03) + (left.m21 * right.m13) + (left.m22 * right.m23) + (left.m23 * right.m33),
                (left.m30 * right.m00) + (left.m31 * right.m10) + (left.m32 * right.m20) + (left.m33 * right.m30),
                (left.m30 * right.m01) + (left.m31 * right.m11) + (left.m32 * right.m21) + (left.m33 * right.m31),
                (left.m30 * right.m02) + (left.m31 * right.m12) + (left.m32 * right.m22) + (left.m33 * right.m32),
                (left.m30 * right.m03) + (left.m31 * right.m13) + (left.m32 * right.m23) + (left.m33 * right.m33));
        }
    }
}
