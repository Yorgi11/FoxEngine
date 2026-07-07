using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Diagnostics;
using FoxEngine.Contracts.Modules;
using FoxEngine.Contracts.Resources;
using FoxEngine.Contracts.Runtime;

namespace FoxEngine.Runtime;

internal sealed class RuntimeModuleContext : IModuleContext
{
    public ICapabilityResolver Capabilities { get; }
    public IEngineLogger Logger { get; }
    public IEngineClock Clock { get; }
    public IResourceRegistry Resources { get; }
    public bool IsHeadless { get; }

    public RuntimeModuleContext(
        ICapabilityResolver capabilities,
        IEngineLogger logger,
        IEngineClock clock,
        IResourceRegistry resources,
        bool isHeadless)
    {
        Capabilities = capabilities;
        Logger = logger;
        Clock = clock;
        Resources = resources;
        IsHeadless = isHeadless;
    }
}
