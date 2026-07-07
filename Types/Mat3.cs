namespace FoxEngine.Types
{
    public struct Mat3(
        float m00,
        float m01,
        float m02,
        float m10,
        float m11,
        float m12,
        float m20,
        float m21,
        float m22)
    {
        public float m00 = m00;
        public float m01 = m01;
        public float m02 = m02;
        public float m10 = m10;
        public float m11 = m11;
        public float m12 = m12;
        public float m20 = m20;
        public float m21 = m21;
        public float m22 = m22;

        public float M00 { readonly get => m00; set => m00 = value; }
        public float M01 { readonly get => m01; set => m01 = value; }
        public float M02 { readonly get => m02; set => m02 = value; }
        public float M10 { readonly get => m10; set => m10 = value; }
        public float M11 { readonly get => m11; set => m11 = value; }
        public float M12 { readonly get => m12; set => m12 = value; }
        public float M20 { readonly get => m20; set => m20 = value; }
        public float M21 { readonly get => m21; set => m21 = value; }
        public float M22 { readonly get => m22; set => m22 = value; }

        public readonly float Determinant =>
            (m00 * ((m11 * m22) - (m12 * m21))) -
            (m01 * ((m10 * m22) - (m12 * m20))) +
            (m02 * ((m10 * m21) - (m11 * m20)));

        public readonly Mat3 Transposed => new(
            m00, m10, m20,
            m01, m11, m21,
            m02, m12, m22);

        public readonly Mat3 Inverse
        {
            get
            {
                float determinant = Determinant;

                if (determinant == 0.0f)
                    return Identity;

                float inverseDeterminant = 1.0f / determinant;

                return new Mat3(
                    ((m11 * m22) - (m12 * m21)) * inverseDeterminant,
                    ((m02 * m21) - (m01 * m22)) * inverseDeterminant,
                    ((m01 * m12) - (m02 * m11)) * inverseDeterminant,
                    ((m12 * m20) - (m10 * m22)) * inverseDeterminant,
                    ((m00 * m22) - (m02 * m20)) * inverseDeterminant,
                    ((m02 * m10) - (m00 * m12)) * inverseDeterminant,
                    ((m10 * m21) - (m11 * m20)) * inverseDeterminant,
                    ((m01 * m20) - (m00 * m21)) * inverseDeterminant,
                    ((m00 * m11) - (m01 * m10)) * inverseDeterminant);
            }
        }

        public static Mat3 Zero => new(
            0.0f, 0.0f, 0.0f,
            0.0f, 0.0f, 0.0f,
            0.0f, 0.0f, 0.0f);

        public static Mat3 Identity => new(
            1.0f, 0.0f, 0.0f,
            0.0f, 1.0f, 0.0f,
            0.0f, 0.0f, 1.0f);

        public Mat3(float value) : this(
            value, value, value,
            value, value, value,
            value, value, value)
        { }

        public Mat3(Vec3 row0, Vec3 row1, Vec3 row2) : this(
            row0.x, row0.y, row0.z,
            row1.x, row1.y, row1.z,
            row2.x, row2.y, row2.z)
        { }

        public static Mat3 Translate(Vec2 translation)
        {
            return new Mat3(
                1.0f, 0.0f, translation.x,
                0.0f, 1.0f, translation.y,
                0.0f, 0.0f, 1.0f);
        }

        public static Mat3 Scale(Vec2 scale)
        {
            return new Mat3(
                scale.x, 0.0f, 0.0f,
                0.0f, scale.y, 0.0f,
                0.0f, 0.0f, 1.0f);
        }

        public static Mat3 Rotate(float radians)
        {
            float c = System.MathF.Cos(radians);
            float s = System.MathF.Sin(radians);

            return new Mat3(
                c, -s, 0.0f,
                s, c, 0.0f,
                0.0f, 0.0f, 1.0f);
        }

        public readonly Vec3 GetRow(int index)
        {
            return index switch
            {
                0 => new Vec3(m00, m01, m02),
                1 => new Vec3(m10, m11, m12),
                2 => new Vec3(m20, m21, m22),
                _ => Vec3.Zero
            };
        }

        public readonly Vec3 GetColumn(int index)
        {
            return index switch
            {
                0 => new Vec3(m00, m10, m20),
                1 => new Vec3(m01, m11, m21),
                2 => new Vec3(m02, m12, m22),
                _ => Vec3.Zero
            };
        }

        public static Mat3 operator +(Mat3 value) => value;

        public static Mat3 operator -(Mat3 value)
        {
            return value * -1.0f;
        }

        public static Mat3 operator +(Mat3 left, Mat3 right)
        {
            return new Mat3(
                left.m00 + right.m00, left.m01 + right.m01, left.m02 + right.m02,
                left.m10 + right.m10, left.m11 + right.m11, left.m12 + right.m12,
                left.m20 + right.m20, left.m21 + right.m21, left.m22 + right.m22);
        }

        public static Mat3 operator -(Mat3 left, Mat3 right)
        {
            return new Mat3(
                left.m00 - right.m00, left.m01 - right.m01, left.m02 - right.m02,
                left.m10 - right.m10, left.m11 - right.m11, left.m12 - right.m12,
                left.m20 - right.m20, left.m21 - right.m21, left.m22 - right.m22);
        }

        public static Mat3 operator *(Mat3 value, float scalar)
        {
            return new Mat3(
                value.m00 * scalar, value.m01 * scalar, value.m02 * scalar,
                value.m10 * scalar, value.m11 * scalar, value.m12 * scalar,
                value.m20 * scalar, value.m21 * scalar, value.m22 * scalar);
        }

        public static Mat3 operator *(float scalar, Mat3 value)
        {
            return value * scalar;
        }

        public static Mat3 operator /(Mat3 value, float scalar)
        {
            return value * (1.0f / scalar);
        }

        public static Vec3 operator *(Mat3 matrix, Vec3 vector)
        {
            return new Vec3(
                (matrix.m00 * vector.x) + (matrix.m01 * vector.y) + (matrix.m02 * vector.z),
                (matrix.m10 * vector.x) + (matrix.m11 * vector.y) + (matrix.m12 * vector.z),
                (matrix.m20 * vector.x) + (matrix.m21 * vector.y) + (matrix.m22 * vector.z));
        }

        public static Mat3 operator *(Mat3 left, Mat3 right)
        {
            return new Mat3(
                (left.m00 * right.m00) + (left.m01 * right.m10) + (left.m02 * right.m20),
                (left.m00 * right.m01) + (left.m01 * right.m11) + (left.m02 * right.m21),
                (left.m00 * right.m02) + (left.m01 * right.m12) + (left.m02 * right.m22),
                (left.m10 * right.m00) + (left.m11 * right.m10) + (left.m12 * right.m20),
                (left.m10 * right.m01) + (left.m11 * right.m11) + (left.m12 * right.m21),
                (left.m10 * right.m02) + (left.m11 * right.m12) + (left.m12 * right.m22),
                (left.m20 * right.m00) + (left.m21 * right.m10) + (left.m22 * right.m20),
                (left.m20 * right.m01) + (left.m21 * right.m11) + (left.m22 * right.m21),
                (left.m20 * right.m02) + (left.m21 * right.m12) + (left.m22 * right.m22));
        }
    }
}
