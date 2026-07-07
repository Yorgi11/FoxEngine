namespace FoxEngine.Contracts.Capabilities;

public interface ICapabilityRegistry
{
    void Register<TCapability>(
        CapabilityId id,
        TCapability capability)
        where TCapability : class, IEngineCapability;

    bool TryRegister<TCapability>(
        CapabilityId id,
        TCapability capability)
        where TCapability : class, IEngineCapability;
}
