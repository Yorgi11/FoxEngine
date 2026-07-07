namespace FoxEngine.Contracts.Capabilities;

public enum RequirementKind
{
    Required,
    Optional
}

public sealed record CapabilityRequirement
{
    public required CapabilityId CapabilityId { get; init; }
    public required Type ContractType { get; init; }
    public RequirementKind Kind { get; init; } = RequirementKind.Required;
    public Version? MinimumVersion { get; init; }
    public bool AllowEquivalentCapability { get; init; } = true;
}
