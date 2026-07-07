using System.Diagnostics.CodeAnalysis;
using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;

namespace FoxEngine.Runtime;

public sealed class CapabilityResolver : ICapabilityResolver
{
    private readonly CapabilityRegistry registry;
    private readonly IReadOnlyList<CapabilityBinding> bindings;

    public CapabilityResolver(CapabilityRegistry registry, IReadOnlyList<CapabilityBinding>? bindings = null)
    {
        this.registry = registry;
        this.bindings = bindings ?? Array.Empty<CapabilityBinding>();
    }

    public TCapability GetRequired<TCapability>(CapabilityId id)
        where TCapability : class, IEngineCapability
    {
        if (TryGet<TCapability>(id, out TCapability? capability))
            return capability!;

        throw new EngineException($"Required capability '{id}' was not resolved as '{typeof(TCapability).FullName}'.");
    }

    public bool TryGet<TCapability>(
        CapabilityId id,
        [NotNullWhen(true)]
        out TCapability? capability)
        where TCapability : class, IEngineCapability
    {
        capability = null;
        CapabilityId resolvedId = bindings.FirstOrDefault(b => b.RequestedCapability == id)?.ProvidedCapability ?? id;

        if (registry.TryGetExact(resolvedId, out RegisteredCapability? exact))
            return TryCast(exact, out capability);

        RegisteredCapability[] equivalents = registry.FindEquivalent(resolvedId).ToArray();
        if (equivalents.Length != 1)
            return false;

        return TryCast(equivalents[0], out capability);
    }

    private static bool TryCast<TCapability>(RegisteredCapability? registered, out TCapability? capability)
        where TCapability : class, IEngineCapability
    {
        capability = registered?.Instance as TCapability;
        return capability is not null;
    }
}

internal sealed class EmptyCapabilityResolver : ICapabilityResolver
{
    public static EmptyCapabilityResolver Instance { get; } = new();

    public TCapability GetRequired<TCapability>(CapabilityId id)
        where TCapability : class, IEngineCapability
    {
        throw new EngineException($"No capability resolver is available for '{id}'.");
    }

    public bool TryGet<TCapability>(
        CapabilityId id,
        [NotNullWhen(true)]
        out TCapability? capability)
        where TCapability : class, IEngineCapability
    {
        capability = null;
        return false;
    }
}
