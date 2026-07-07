using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;

namespace FoxEngine.Runtime;

public sealed record RegisteredCapability
{
    public required CapabilityId Id { get; init; }
    public required Type ContractType { get; init; }
    public required IEngineCapability Instance { get; init; }
    public required ModuleId ProviderModuleId { get; init; }
    public Version Version { get; init; } = new(1, 0, 0);
    public IReadOnlyList<CapabilityId> EquivalentTo { get; init; } = Array.Empty<CapabilityId>();
}
