namespace FoxEngine.Math;
public static class FMath
{
    private const float Epsilon = 0.000001f;
    private const float ParallelThreshold = 0.9995f;

    // ---------------------------------------------------------------------
    // Utility
    // ---------------------------------------------------------------------

    public static float Clamp(float value, float min, float max)
    {
        return MathF.Max(min, MathF.Min(max, value));
    }

    public static float Clamp01(float value)
    {
        return Clamp(value, 0.0f, 1.0f);
    }

    // ---------------------------------------------------------------------
    // Lerp
    //
    // These methods are intentionally unclamped. This allows extrapolation
    // when t is less than 0 or greater than 1.
    // ---------------------------------------------------------------------

    public static float Lerp(float a, float b, float t)
    {
        return a + ((b - a) * t);
    }

    public static Vec2 Lerp(Vec2 a, Vec2 b, float t)
    {
        return a + ((b - a) * t);
    }

    public static Vec3 Lerp(Vec3 a, Vec3 b, float t)
    {
        return a + ((b - a) * t);
    }

    public static Vec4 Lerp(Vec4 a, Vec4 b, float t)
    {
        return a + ((b - a) * t);
    }

    public static Quat Lerp(Quat a, Quat b, float t)
    {
        return (a + ((b - a) * t)).Normalized;
    }

    public static Color Lerp(Color a, Color b, float t)
    {
        return a + ((b - a) * t);
    }

    public static Mat3 Lerp(Mat3 a, Mat3 b, float t)
    {
        return a + ((b - a) * t);
    }

    public static Mat4 Lerp(Mat4 a, Mat4 b, float t)
    {
        return a + ((b - a) * t);
    }

    // ---------------------------------------------------------------------
    // Clamped Lerp
    // ---------------------------------------------------------------------

    public static float LerpClamped(float a, float b, float t)
    {
        return Lerp(a, b, Clamp01(t));
    }

    public static Vec2 LerpClamped(Vec2 a, Vec2 b, float t)
    {
        return Lerp(a, b, Clamp01(t));
    }

    public static Vec3 LerpClamped(Vec3 a, Vec3 b, float t)
    {
        return Lerp(a, b, Clamp01(t));
    }

    public static Vec4 LerpClamped(Vec4 a, Vec4 b, float t)
    {
        return Lerp(a, b, Clamp01(t));
    }

    public static Quat LerpClamped(Quat a, Quat b, float t)
    {
        return Lerp(a, b, Clamp01(t));
    }

    public static Color LerpClamped(Color a, Color b, float t)
    {
        return Lerp(a, b, Clamp01(t));
    }

    public static Mat3 LerpClamped(Mat3 a, Mat3 b, float t)
    {
        return Lerp(a, b, Clamp01(t));
    }

    public static Mat4 LerpClamped(Mat4 a, Mat4 b, float t)
    {
        return Lerp(a, b, Clamp01(t));
    }

    // ---------------------------------------------------------------------
    // FLerp
    //
    // The function transforms interpolation time:
    //
    // transformedT = function(t)
    //
    // Examples:
    // FMath.FLerp(a, b, t, x => x * x);
    // FMath.FLerp(a, b, t, FMath.SmoothStep);
    // ---------------------------------------------------------------------

    public static float FLerp(
        float a,
        float b,
        float t,
        Func<float, float> function)
    {
        ArgumentNullException.ThrowIfNull(function);
        return Lerp(a, b, function(t));
    }

    public static Vec2 FLerp(
        Vec2 a,
        Vec2 b,
        float t,
        Func<float, float> function)
    {
        ArgumentNullException.ThrowIfNull(function);
        return Lerp(a, b, function(t));
    }

    public static Vec3 FLerp(
        Vec3 a,
        Vec3 b,
        float t,
        Func<float, float> function)
    {
        ArgumentNullException.ThrowIfNull(function);
        return Lerp(a, b, function(t));
    }

    public static Vec4 FLerp(
        Vec4 a,
        Vec4 b,
        float t,
        Func<float, float> function)
    {
        ArgumentNullException.ThrowIfNull(function);
        return Lerp(a, b, function(t));
    }

    public static Quat FLerp(
        Quat a,
        Quat b,
        float t,
        Func<float, float> function)
    {
        ArgumentNullException.ThrowIfNull(function);
        return Lerp(a, b, function(t));
    }

    public static Color FLerp(
        Color a,
        Color b,
        float t,
        Func<float, float> function)
    {
        ArgumentNullException.ThrowIfNull(function);
        return Lerp(a, b, function(t));
    }

    public static Mat3 FLerp(
        Mat3 a,
        Mat3 b,
        float t,
        Func<float, float> function)
    {
        ArgumentNullException.ThrowIfNull(function);
        return Lerp(a, b, function(t));
    }

    public static Mat4 FLerp(
        Mat4 a,
        Mat4 b,
        float t,
        Func<float, float> function)
    {
        ArgumentNullException.ThrowIfNull(function);
        return Lerp(a, b, function(t));
    }

    // ---------------------------------------------------------------------
    // Vec2 Slerp
    // ---------------------------------------------------------------------

    public static Vec2 Slerp(Vec2 a, Vec2 b, float t)
    {
        float magnitudeA = a.Length;
        float magnitudeB = b.Length;

        if (magnitudeA <= Epsilon || magnitudeB <= Epsilon)
            return Lerp(a, b, t);

        Vec2 directionA = a / magnitudeA;
        Vec2 directionB = b / magnitudeB;

        float dot = Clamp(Vec2.Dot(directionA, directionB), -1.0f, 1.0f);
        Vec2 direction;

        if (dot > ParallelThreshold)
        {
            direction = Lerp(directionA, directionB, t).Normalized;
        }
        else if (dot < -ParallelThreshold)
        {
            // Opposite vectors do not define a unique rotation direction.
            // This selects a deterministic perpendicular direction.
            Vec2 perpendicular = new(-directionA.Y, directionA.X);

            float angle = MathF.PI * t;

            direction =
                (directionA * MathF.Cos(angle)) +
                (perpendicular * MathF.Sin(angle));
        }
        else
        {
            float angle = MathF.Acos(dot) * t;

            Vec2 relative =
                (directionB - (directionA * dot)).Normalized;

            direction =
                (directionA * MathF.Cos(angle)) +
                (relative * MathF.Sin(angle));
        }

        float magnitude = Lerp(magnitudeA, magnitudeB, t);

        return direction * magnitude;
    }

    // ---------------------------------------------------------------------
    // Vec3 Slerp
    // ---------------------------------------------------------------------

    public static Vec3 Slerp(Vec3 a, Vec3 b, float t)
    {
        float magnitudeA = a.Length;
        float magnitudeB = b.Length;

        if (magnitudeA <= Epsilon || magnitudeB <= Epsilon)
            return Lerp(a, b, t);

        Vec3 directionA = a / magnitudeA;
        Vec3 directionB = b / magnitudeB;

        float dot = Clamp(Vec3.Dot(directionA, directionB), -1.0f, 1.0f);
        Vec3 direction;

        if (dot > ParallelThreshold)
        {
            direction = Lerp(directionA, directionB, t).Normalized;
        }
        else if (dot < -ParallelThreshold)
        {
            Vec3 perpendicular = GetPerpendicular(directionA);

            float angle = MathF.PI * t;

            direction =
                (directionA * MathF.Cos(angle)) +
                (perpendicular * MathF.Sin(angle));
        }
        else
        {
            float angle = MathF.Acos(dot) * t;

            Vec3 relative =
                (directionB - (directionA * dot)).Normalized;

            direction =
                (directionA * MathF.Cos(angle)) +
                (relative * MathF.Sin(angle));
        }

        float magnitude = Lerp(magnitudeA, magnitudeB, t);

        return direction * magnitude;
    }

    // ---------------------------------------------------------------------
    // Vec4 Slerp
    // ---------------------------------------------------------------------

    public static Vec4 Slerp(Vec4 a, Vec4 b, float t)
    {
        float magnitudeA = a.Length;
        float magnitudeB = b.Length;

        if (magnitudeA <= Epsilon || magnitudeB <= Epsilon)
            return Lerp(a, b, t);

        Vec4 directionA = a / magnitudeA;
        Vec4 directionB = b / magnitudeB;

        float dot = Clamp(Vec4.Dot(directionA, directionB), -1.0f, 1.0f);
        Vec4 direction;

        if (dot > ParallelThreshold)
        {
            direction = Lerp(directionA, directionB, t).Normalized;
        }
        else if (dot < -ParallelThreshold)
        {
            Vec4 perpendicular = GetPerpendicular(directionA);

            float angle = MathF.PI * t;

            direction =
                (directionA * MathF.Cos(angle)) +
                (perpendicular * MathF.Sin(angle));
        }
        else
        {
            float angle = MathF.Acos(dot) * t;

            Vec4 relative =
                (directionB - (directionA * dot)).Normalized;

            direction =
                (directionA * MathF.Cos(angle)) +
                (relative * MathF.Sin(angle));
        }

        float magnitude = Lerp(magnitudeA, magnitudeB, t);

        return direction * magnitude;
    }

    // ---------------------------------------------------------------------
    // Quaternion Slerp
    //
    // Quaternion interpolation is separate from vector Slerp because q and
    // -q represent the same rotation. Negating b when the dot product is
    // negative guarantees interpolation along the shortest rotation path.
    // ---------------------------------------------------------------------

    public static Quat Slerp(Quat a, Quat b, float t)
    {
        a = a.Normalized;
        b = b.Normalized;

        float dot = Quat.Dot(a, b);

        if (dot < 0.0f)
        {
            b = -b;
            dot = -dot;
        }

        dot = Clamp(dot, -1.0f, 1.0f);

        if (dot > ParallelThreshold)
            return Lerp(a, b, t);

        float initialAngle = MathF.Acos(dot);
        float sinInitialAngle = MathF.Sin(initialAngle);

        if (MathF.Abs(sinInitialAngle) <= Epsilon)
            return a;

        float weightA =
            MathF.Sin((1.0f - t) * initialAngle) /
            sinInitialAngle;

        float weightB =
            MathF.Sin(t * initialAngle) /
            sinInitialAngle;

        return ((a * weightA) + (b * weightB)).Normalized;
    }

    // ---------------------------------------------------------------------
    // Common interpolation curves
    // ---------------------------------------------------------------------

    public static float SmoothStep(float t)
    {
        t = Clamp01(t);
        return t * t * (3.0f - (2.0f * t));
    }

    public static float SmootherStep(float t)
    {
        t = Clamp01(t);

        return t * t * t *
               ((t * ((t * 6.0f) - 15.0f)) + 10.0f);
    }

    // ---------------------------------------------------------------------
    // Internal helpers
    // ---------------------------------------------------------------------

    private static Vec3 GetPerpendicular(Vec3 vector)
    {
        Vec3 axis;

        float absX = MathF.Abs(vector.X);
        float absY = MathF.Abs(vector.Y);
        float absZ = MathF.Abs(vector.Z);

        if (absX <= absY && absX <= absZ)
            axis = Vec3.Right;
        else if (absY <= absZ)
            axis = Vec3.Up;
        else
            axis = Vec3.Forward;

        return Vec3.Cross(vector, axis).Normalized;
    }

    private static Vec4 GetPerpendicular(Vec4 vector)
    {
        float absX = MathF.Abs(vector.X);
        float absY = MathF.Abs(vector.Y);
        float absZ = MathF.Abs(vector.Z);
        float absW = MathF.Abs(vector.W);

        Vec4 basis;

        if (absX <= absY && absX <= absZ && absX <= absW)
            basis = new Vec4(1.0f, 0.0f, 0.0f, 0.0f);
        else if (absY <= absZ && absY <= absW)
            basis = new Vec4(0.0f, 1.0f, 0.0f, 0.0f);
        else if (absZ <= absW)
            basis = new Vec4(0.0f, 0.0f, 1.0f, 0.0f);
        else
            basis = new Vec4(0.0f, 0.0f, 0.0f, 1.0f);

        return (
            basis -
            (vector * Vec4.Dot(vector, basis))
        ).Normalized;
    }
}
