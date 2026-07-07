using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Diagnostics;
using FoxEngine.Contracts.Resources;
using FoxEngine.Contracts.Runtime;

namespace FoxEngine.Runtime;

public sealed class GameContext
{
    private readonly Action? requestStop;

    public static GameContext Empty { get; } = new(
        EmptyCapabilityResolver.Instance,
        NullEngineLogger.Instance,
        new EngineClock(),
        new RuntimeResourceRegistry(),
        true,
        null);

    public ICapabilityResolver Capabilities { get; }
    public IEngineLogger Logger { get; }
    public IEngineClock Clock { get; }
    public IResourceRegistry Resources { get; }
    public bool IsHeadless { get; }
    public bool StopRequested { get; private set; }

    internal GameContext(
        ICapabilityResolver capabilities,
        IEngineLogger logger,
        IEngineClock clock,
        IResourceRegistry resources,
        bool isHeadless,
        Action? requestStop)
    {
        Capabilities = capabilities;
        Logger = logger;
        Clock = clock;
        Resources = resources;
        IsHeadless = isHeadless;
        this.requestStop = requestStop;
    }

    public void RequestStop()
    {
        StopRequested = true;
        requestStop?.Invoke();
    }
}
