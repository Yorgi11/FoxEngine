namespace FoxEngine.Contracts.Capabilities;

public sealed record CapabilityDescriptor
{
    public required CapabilityId Id { get; init; }
    public required Type ContractType { get; init; }
    public required string Name { get; init; }
    public Version Version { get; init; } = new(1, 0, 0);
    public IReadOnlyList<CapabilityId> EquivalentTo { get; init; } = Array.Empty<CapabilityId>();
    public bool IsOptional { get; init; }
}
