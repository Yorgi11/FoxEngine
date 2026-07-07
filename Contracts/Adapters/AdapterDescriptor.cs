namespace FoxEngine.Contracts.Adapters;

public sealed record AdapterDescriptor
{
    public required CapabilityId SourceCapability { get; init; }
    public required CapabilityId TargetCapability { get; init; }
    public required Type SourceContractType { get; init; }
    public required Type TargetContractType { get; init; }
}
