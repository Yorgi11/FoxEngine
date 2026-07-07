using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Diagnostics;
using FoxEngine.Contracts.Resources;
using FoxEngine.Contracts.Runtime;

namespace FoxEngine.Contracts.Modules;

public interface IModuleContext
{
    ICapabilityResolver Capabilities { get; }
    IEngineLogger Logger { get; }
    IEngineClock Clock { get; }
    IResourceRegistry Resources { get; }
    bool IsHeadless { get; }
}
