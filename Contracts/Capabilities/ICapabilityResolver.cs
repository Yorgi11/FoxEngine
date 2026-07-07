using System.Diagnostics.CodeAnalysis;

namespace FoxEngine.Contracts.Capabilities;

public interface ICapabilityResolver
{
    TCapability GetRequired<TCapability>(CapabilityId id)
        where TCapability : class, IEngineCapability;

    bool TryGet<TCapability>(
        CapabilityId id,
        [NotNullWhen(true)]
        out TCapability? capability)
        where TCapability : class, IEngineCapability;
}
