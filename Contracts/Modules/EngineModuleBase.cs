using FoxEngine.Contracts.Capabilities;

namespace FoxEngine.Contracts.Modules;

public abstract class EngineModuleBase : IEngineModule
{
    public abstract ModuleDescriptor Descriptor { get; }

    public abstract void RegisterCapabilities(ICapabilityRegistry registry);

    public virtual ValueTask ConfigureAsync(IModuleConfig config, CancellationToken cancellationToken)
        => ValueTask.CompletedTask;

    public virtual ValueTask InitializeAsync(IModuleContext context, CancellationToken cancellationToken)
        => ValueTask.CompletedTask;

    public virtual ValueTask StartAsync(IModuleContext context, CancellationToken cancellationToken)
        => ValueTask.CompletedTask;

    public virtual ValueTask StopAsync(IModuleContext context, CancellationToken cancellationToken)
        => ValueTask.CompletedTask;

    public virtual ValueTask DisposeAsync()
        => ValueTask.CompletedTask;
}
