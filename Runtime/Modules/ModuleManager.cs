using FoxEngine.Contracts.Diagnostics;
using FoxEngine.Contracts.Modules;
using FoxEngine.Contracts.Runtime;

namespace FoxEngine.Runtime;

internal sealed class ModuleManager
{
    private readonly IEngineLogger logger;
    private readonly List<ModuleRecord> modules;

    public IReadOnlyList<ModuleRecord> Modules => modules;

    public ModuleManager(IEnumerable<IEngineModule> engineModules, IEngineLogger logger)
    {
        this.logger = logger;
        modules = engineModules.Select(m => new ModuleRecord
        {
            Module = m,
            Descriptor = m.Descriptor
        }).ToList();
    }

    public ValidationResult Validate()
    {
        return new CapabilityGraph(modules.Select(m => m.Descriptor).ToArray()).Validate();
    }

    public void RegisterCapabilities(CapabilityRegistry registry)
    {
        foreach (ModuleRecord record in modules)
        {
            registry.BeginProvider(record.Descriptor);
            try
            {
                record.Module.RegisterCapabilities(registry);
            }
            finally
            {
                registry.EndProvider();
            }
        }
    }

    public async ValueTask ConfigureAsync(IModuleConfig config, CancellationToken cancellationToken)
    {
        foreach (ModuleRecord record in modules)
            await RunLifecycleAsync(record, ModuleState.Configured, ct => record.Module.ConfigureAsync(config, ct), cancellationToken);
    }

    public async ValueTask InitializeAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        foreach (ModuleRecord record in modules)
            await RunLifecycleAsync(record, ModuleState.Initialized, ct => record.Module.InitializeAsync(context, ct), cancellationToken);
    }

    public async ValueTask StartAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        foreach (ModuleRecord record in modules)
            await RunLifecycleAsync(record, ModuleState.Started, ct => record.Module.StartAsync(context, ct), cancellationToken);
    }

    public async ValueTask StopAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        foreach (ModuleRecord record in modules.AsEnumerable().Reverse())
        {
            if (record.State != ModuleState.Started)
                continue;

            try
            {
                await record.Module.StopAsync(context, cancellationToken);
                record.State = ModuleState.Stopped;
            }
            catch (Exception exception)
            {
                record.State = ModuleState.Failed;
                record.Failure = exception;
                logger.Log(EngineLogLevel.Error, $"Module '{record.Descriptor.Id}' failed during stop.", exception);
            }
        }
    }

    public void Update(in EngineTime time)
    {
        foreach (ModuleRecord record in modules)
        {
            if (record.State == ModuleState.Started && record.Module is IUpdateSystem updateSystem)
                updateSystem.Update(time);
        }
    }

    public async ValueTask DisposeAsync()
    {
        List<Exception> failures = new();

        foreach (ModuleRecord record in modules.AsEnumerable().Reverse())
        {
            if (record.State == ModuleState.Disposed)
                continue;

            try
            {
                await record.Module.DisposeAsync();
                record.State = ModuleState.Disposed;
            }
            catch (Exception exception)
            {
                failures.Add(exception);
                record.State = ModuleState.Failed;
                record.Failure = exception;
                logger.Log(EngineLogLevel.Error, $"Module '{record.Descriptor.Id}' failed during dispose.", exception);
            }
        }

        if (failures.Count == 1)
            throw failures[0];

        if (failures.Count > 1)
            throw new AggregateException(failures);
    }

    private static async ValueTask RunLifecycleAsync(
        ModuleRecord record,
        ModuleState successState,
        Func<CancellationToken, ValueTask> action,
        CancellationToken cancellationToken)
    {
        try
        {
            await action(cancellationToken);
            record.State = successState;
        }
        catch (Exception exception)
        {
            record.State = ModuleState.Failed;
            record.Failure = exception;
            throw new EngineException($"Module '{record.Descriptor.Id}' failed during lifecycle state '{successState}'.", exception);
        }
    }
}
