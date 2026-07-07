namespace FoxEngine.Runtime;

public sealed class FixedStepScheduler
{
    private float accumulatedSeconds;

    public float FixedDeltaSeconds { get; }
    public int MaxStepsPerFrame { get; }

    public FixedStepScheduler(float fixedDeltaSeconds, int maxStepsPerFrame)
    {
        if (fixedDeltaSeconds <= 0.0f)
            throw new ArgumentOutOfRangeException(nameof(fixedDeltaSeconds));

        if (maxStepsPerFrame <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxStepsPerFrame));

        FixedDeltaSeconds = fixedDeltaSeconds;
        MaxStepsPerFrame = maxStepsPerFrame;
    }

    public int AccumulateAndGetStepCount(float frameDeltaSeconds)
    {
        accumulatedSeconds += MathF.Max(0.0f, frameDeltaSeconds);
        int steps = 0;

        while (accumulatedSeconds >= FixedDeltaSeconds && steps < MaxStepsPerFrame)
        {
            accumulatedSeconds -= FixedDeltaSeconds;
            steps++;
        }

        if (steps == MaxStepsPerFrame)
            accumulatedSeconds = MathF.Min(accumulatedSeconds, FixedDeltaSeconds);

        return steps;
    }

    public void Reset()
    {
        accumulatedSeconds = 0.0f;
    }
}
