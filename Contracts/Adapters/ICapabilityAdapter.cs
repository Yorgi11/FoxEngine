using FoxEngine.Contracts.Modules;

namespace FoxEngine.Contracts.Adapters;

public interface ICapabilityAdapter : IEngineModule
{
    AdapterDescriptor AdapterDescriptor { get; }
}
