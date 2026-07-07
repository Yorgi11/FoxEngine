namespace FoxEngine.Contracts.Adapters;

public sealed record AdapterBinding
{
    public required ModuleId AdapterModule { get; init; }
    public required CapabilityId SourceCapability { get; init; }
    public required CapabilityId TargetCapability { get; init; }
}
