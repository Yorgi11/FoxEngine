using FoxEngine.Contracts.Modules;

namespace FoxEngine.Runtime;

internal sealed class ModuleRecord
{
    public required IEngineModule Module { get; init; }
    public required ModuleDescriptor Descriptor { get; init; }
    public ModuleState State { get; set; } = ModuleState.Created;
    public Exception? Failure { get; set; }
}
