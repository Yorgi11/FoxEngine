using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Modules;

namespace FoxEngine.Runtime;

public sealed class CapabilityRegistry : ICapabilityRegistry
{
    private readonly Dictionary<CapabilityId, RegisteredCapability> byId = new();
    private ModuleDescriptor? currentProvider;

    public IReadOnlyCollection<RegisteredCapability> Registered => byId.Values;

    public void Register<TCapability>(CapabilityId id, TCapability capability)
        where TCapability : class, IEngineCapability
    {
        if (!TryRegister(id, capability))
            throw new EngineException($"Capability '{id}' is already registered or invalid.");
    }

    public bool TryRegister<TCapability>(CapabilityId id, TCapability capability)
        where TCapability : class, IEngineCapability
    {
        if (capability is null || string.IsNullOrWhiteSpace(id.Value) || byId.ContainsKey(id))
            return false;

        if (capability.CapabilityId != id)
            return false;

        ModuleId providerId = currentProvider?.Id ?? new ModuleId("fxe.runtime");
        CapabilityDescriptor? descriptor = currentProvider?.Provides.FirstOrDefault(p => p.Id == id);

        Register(
            id,
            typeof(TCapability),
            capability,
            providerId,
            descriptor?.Version ?? new Version(1, 0, 0),
            descriptor?.EquivalentTo ?? Array.Empty<CapabilityId>());

        return true;
    }

    internal void BeginProvider(ModuleDescriptor descriptor)
    {
        currentProvider = descriptor;
    }

    internal void EndProvider()
    {
        currentProvider = null;
    }

    internal void Register(
        CapabilityId id,
        Type contractType,
        IEngineCapability capability,
        ModuleId providerModuleId,
        Version version,
        IReadOnlyList<CapabilityId> equivalentTo)
    {
        ArgumentNullException.ThrowIfNull(contractType);
        ArgumentNullException.ThrowIfNull(capability);

        if (string.IsNullOrWhiteSpace(id.Value))
            throw new ArgumentException("Capability id cannot be empty.", nameof(id));

        if (!contractType.IsInstanceOfType(capability))
            throw new EngineException($"Capability '{id}' is not assignable to contract '{contractType.FullName}'.");

        if (byId.ContainsKey(id))
            throw new EngineException($"Capability '{id}' is already registered.");

        byId.Add(id, new RegisteredCapability
        {
            Id = id,
            ContractType = contractType,
            Instance = capability,
            ProviderModuleId = providerModuleId,
            Version = version,
            EquivalentTo = equivalentTo
        });
    }

    internal bool TryGetExact(CapabilityId id, out RegisteredCapability? capability)
    {
        return byId.TryGetValue(id, out capability);
    }

    internal IReadOnlyList<RegisteredCapability> FindEquivalent(CapabilityId id)
    {
        return byId.Values.Where(c => c.EquivalentTo.Contains(id)).ToArray();
    }
}
