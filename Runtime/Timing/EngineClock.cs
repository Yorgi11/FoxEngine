using FoxEngine.Contracts.Runtime;

namespace FoxEngine.Runtime;

public sealed class EngineClock : IEngineClock
{
    private double totalSeconds;
    private float fixedDeltaSeconds = 1.0f / 60.0f;
    private ulong frameIndex;
    private ulong fixedFrameIndex;

    public EngineTime Time { get; private set; } = new()
    {
        TotalSeconds = 0.0,
        DeltaSeconds = 0.0f,
        FixedDeltaSeconds = 1.0f / 60.0f,
        FrameIndex = 0,
        FixedFrameIndex = 0
    };

    public EngineClock() { }

    public EngineClock(float fixedDeltaSeconds)
    {
        this.fixedDeltaSeconds = fixedDeltaSeconds;
        Reset();
    }

    public void BeginFrame(float deltaSeconds)
    {
        totalSeconds += deltaSeconds;
        frameIndex++;

        Time = new EngineTime
        {
            TotalSeconds = totalSeconds,
            DeltaSeconds = deltaSeconds,
            FixedDeltaSeconds = fixedDeltaSeconds,
            FrameIndex = frameIndex,
            FixedFrameIndex = fixedFrameIndex
        };
    }

    public void AdvanceFixedFrame()
    {
        fixedFrameIndex++;
        Time = Time with { FixedFrameIndex = fixedFrameIndex };
    }

    public void Reset()
    {
        totalSeconds = 0.0;
        frameIndex = 0;
        fixedFrameIndex = 0;
        Time = new EngineTime
        {
            TotalSeconds = 0.0,
            DeltaSeconds = 0.0f,
            FixedDeltaSeconds = fixedDeltaSeconds,
            FrameIndex = 0,
            FixedFrameIndex = 0
        };
    }
}
