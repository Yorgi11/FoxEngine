using FoxEngine.Contracts.Capabilities;

namespace FoxEngine.Contracts.Modules;

public interface IEngineModule : IAsyncDisposable
{
    ModuleDescriptor Descriptor { get; }

    void RegisterCapabilities(ICapabilityRegistry registry);

    ValueTask ConfigureAsync(
        IModuleConfig config,
        CancellationToken cancellationToken);

    ValueTask InitializeAsync(
        IModuleContext context,
        CancellationToken cancellationToken);

    ValueTask StartAsync(
        IModuleContext context,
        CancellationToken cancellationToken);

    ValueTask StopAsync(
        IModuleContext context,
        CancellationToken cancellationToken);
}
