using FoxEngine.Contracts.Capabilities;

namespace FoxEngine.Contracts.Modules;

public sealed record ModuleDescriptor
{
    public required ModuleId Id { get; init; }
    public required string Name { get; init; }
    public Version Version { get; init; } = new(1, 0, 0);
    public IReadOnlyList<CapabilityDescriptor> Provides { get; init; } = Array.Empty<CapabilityDescriptor>();
    public IReadOnlyList<CapabilityRequirement> Requires { get; init; } = Array.Empty<CapabilityRequirement>();
    public IReadOnlyList<CapabilityRequirement> Optional { get; init; } = Array.Empty<CapabilityRequirement>();
    public IReadOnlyList<ModuleId> ConflictsWith { get; init; } = Array.Empty<ModuleId>();
}
