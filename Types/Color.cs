namespace FoxEngine.Types
{
    public struct Color(float r, float g, float b, float a)
    {
        public float r = r;
        public float g = g;
        public float b = b;
        public float a = a;

        public float R
        {
            readonly get => r;
            set => r = value;
        }

        public float G
        {
            readonly get => g;
            set => g = value;
        }

        public float B
        {
            readonly get => b;
            set => b = value;
        }

        public float A
        {
            readonly get => a;
            set => a = value;
        }

        public readonly Color Rgb => new(r, g, b, 1.0f);
        public readonly Vec3 ToRgb => new(r, g, b);
        public readonly Vec4 ToRgba => new(r, g, b, a);

        public static Color Clear => new(0.0f, 0.0f, 0.0f, 0.0f);
        public static Color Black => new(0.0f, 0.0f, 0.0f, 1.0f);
        public static Color White => new(1.0f, 1.0f, 1.0f, 1.0f);
        public static Color Red => new(1.0f, 0.0f, 0.0f, 1.0f);
        public static Color Green => new(0.0f, 1.0f, 0.0f, 1.0f);
        public static Color Blue => new(0.0f, 0.0f, 1.0f, 1.0f);

        public Color(float r, float g, float b) : this(r, g, b, 1.0f) { }
        public Color(float value) : this(value, value, value, 1.0f) { }
        public Color(Vec3 rgb) : this(rgb.x, rgb.y, rgb.z, 1.0f) { }
        public Color(Vec4 rgba) : this(rgba.x, rgba.y, rgba.z, rgba.w) { }

        public readonly Color WithAlpha(float alpha)
        {
            return new Color(r, g, b, alpha);
        }

        public readonly Color Clamped01()
        {
            return new Color(
                Clamp01(r),
                Clamp01(g),
                Clamp01(b),
                Clamp01(a));
        }

        public static Color RgbColor(float r, float g, float b)
        {
            return new Color(r, g, b, 1.0f);
        }

        public static Color RgbaColor(float r, float g, float b, float a)
        {
            return new Color(r, g, b, a);
        }

        public static Color operator +(Color value)
        {
            return value;
        }

        public static Color operator -(Color value)
        {
            return new Color(-value.r, -value.g, -value.b, -value.a);
        }

        public static Color operator +(Color left, Color right)
        {
            return new Color(left.r + right.r, left.g + right.g, left.b + right.b, left.a + right.a);
        }

        public static Color operator -(Color left, Color right)
        {
            return new Color(left.r - right.r, left.g - right.g, left.b - right.b, left.a - right.a);
        }

        public static Color operator *(Color left, Color right)
        {
            return new Color(left.r * right.r, left.g * right.g, left.b * right.b, left.a * right.a);
        }

        public static Color operator *(Color value, float scalar)
        {
            return new Color(value.r * scalar, value.g * scalar, value.b * scalar, value.a * scalar);
        }

        public static Color operator *(float scalar, Color value)
        {
            return value * scalar;
        }

        public static Color operator /(Color left, Color right)
        {
            return new Color(left.r / right.r, left.g / right.g, left.b / right.b, left.a / right.a);
        }

        public static Color operator /(Color value, float scalar)
        {
            return new Color(value.r / scalar, value.g / scalar, value.b / scalar, value.a / scalar);
        }

        private static float Clamp01(float value)
        {
            if (value < 0.0f)
                return 0.0f;

            if (value > 1.0f)
                return 1.0f;

            return value;
        }
    }
}
