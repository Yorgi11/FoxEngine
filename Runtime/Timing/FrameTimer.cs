using System.Diagnostics;

namespace FoxEngine.Runtime;

internal sealed class FrameTimer
{
    private readonly Stopwatch stopwatch = new();
    private long lastTicks;

    public void Start()
    {
        stopwatch.Restart();
        lastTicks = stopwatch.ElapsedTicks;
    }

    public float Tick()
    {
        long currentTicks = stopwatch.ElapsedTicks;
        long elapsedTicks = currentTicks - lastTicks;
        lastTicks = currentTicks;

        double seconds = (double)elapsedTicks / Stopwatch.Frequency;
        return MathF.Min((float)seconds, 0.25f);
    }
}
