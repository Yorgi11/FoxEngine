namespace FoxEngine.Contracts.Capabilities;

public sealed record CapabilityBinding
{
    public required CapabilityId RequestedCapability { get; init; }
    public required CapabilityId ProvidedCapability { get; init; }
    public bool IsExplicit { get; init; }
}
