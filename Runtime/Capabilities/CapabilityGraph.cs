using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Diagnostics;
using FoxEngine.Contracts.Modules;

namespace FoxEngine.Runtime;

public sealed class CapabilityGraph
{
    public IReadOnlyList<ModuleDescriptor> Modules { get; }
    public IReadOnlyList<CapabilityDescriptor> ProvidedCapabilities { get; }
    public IReadOnlyList<CapabilityRequirement> RequiredCapabilities { get; }

    public CapabilityGraph(IReadOnlyList<ModuleDescriptor> modules)
    {
        Modules = modules;
        ProvidedCapabilities = modules.SelectMany(m => m.Provides).ToArray();
        RequiredCapabilities = modules
            .SelectMany(m => m.Requires.Concat(m.Optional.Where(r => r.Kind == RequirementKind.Required)))
            .ToArray();
    }

    public ValidationResult Validate()
    {
        ValidationResult result = new();
        ValidateDescriptors(result);
        ValidateRequirements(result);
        return result;
    }

    private void ValidateDescriptors(ValidationResult result)
    {
        foreach (IGrouping<ModuleId, ModuleDescriptor> group in Modules.GroupBy(m => m.Id))
        {
            if (group.Count() > 1)
                result.AddError("FXE003", $"Duplicate module id '{group.Key}'.", group.Key);
        }

        foreach (ModuleDescriptor module in Modules)
        {
            if (string.IsNullOrWhiteSpace(module.Id.Value) || string.IsNullOrWhiteSpace(module.Name) || module.Version is null)
                result.AddError("FXE008", $"Invalid module descriptor '{module.Id}'.", module.Id);

            foreach (CapabilityDescriptor provided in module.Provides)
            {
                if (string.IsNullOrWhiteSpace(provided.Id.Value) ||
                    provided.ContractType is null ||
                    string.IsNullOrWhiteSpace(provided.Name) ||
                    provided.Version is null)
                {
                    result.AddError("FXE008", $"Invalid capability descriptor '{provided.Id}'.", module.Id, provided.Id);
                }
            }

            foreach (CapabilityRequirement requirement in module.Requires.Concat(module.Optional))
            {
                if (string.IsNullOrWhiteSpace(requirement.CapabilityId.Value) || requirement.ContractType is null)
                    result.AddError("FXE008", $"Invalid capability requirement '{requirement.CapabilityId}'.", module.Id, requirement.CapabilityId);
            }

            foreach (ModuleId conflict in module.ConflictsWith)
            {
                if (Modules.Any(m => m.Id == conflict))
                    result.AddError("FXE006", $"Module '{module.Id}' conflicts with '{conflict}'.", module.Id);
            }
        }

        foreach (IGrouping<CapabilityId, CapabilityDescriptor> group in ProvidedCapabilities.GroupBy(p => p.Id))
        {
            if (group.Count() > 1)
                result.AddError("FXE007", $"Duplicate provider for capability '{group.Key}'.", capabilityId: group.Key);
        }
    }

    private void ValidateRequirements(ValidationResult result)
    {
        foreach (CapabilityRequirement requirement in RequiredCapabilities.Where(r => r.Kind == RequirementKind.Required))
        {
            CapabilityDescriptor[] exact = ProvidedCapabilities.Where(p => p.Id == requirement.CapabilityId).ToArray();
            CapabilityDescriptor[] equivalent = requirement.AllowEquivalentCapability
                ? ProvidedCapabilities.Where(p => p.EquivalentTo.Contains(requirement.CapabilityId)).ToArray()
                : Array.Empty<CapabilityDescriptor>();

            CapabilityDescriptor[] matches = exact.Concat(equivalent).Distinct().ToArray();

            if (matches.Length == 0)
            {
                result.AddError("FXE001", $"Missing required capability '{requirement.CapabilityId}'.", capabilityId: requirement.CapabilityId);
                continue;
            }

            if (matches.Length > 1)
            {
                result.AddError("FXE002", $"Multiple providers found for capability '{requirement.CapabilityId}'.", capabilityId: requirement.CapabilityId);
                continue;
            }

            CapabilityDescriptor provider = matches[0];
            if (!requirement.ContractType.IsAssignableFrom(provider.ContractType))
                result.AddError("FXE004", $"Capability '{provider.Id}' contract type does not satisfy '{requirement.ContractType.FullName}'.", capabilityId: provider.Id);

            if (requirement.MinimumVersion is not null && provider.Version < requirement.MinimumVersion)
                result.AddError("FXE005", $"Capability '{provider.Id}' version '{provider.Version}' is lower than required '{requirement.MinimumVersion}'.", capabilityId: provider.Id);
        }
    }
}
