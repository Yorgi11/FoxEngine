using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Modules;
using FoxEngine.Contracts.Runtime;
using FoxEngine.Contracts.Windowing;
using FoxEngine.Runtime;

namespace FoxEngine.Windowing;

public sealed class WindowingModule : EngineModuleBase, IUpdateSystem
{
    private readonly WindowSystem windowSystem = new();
    private readonly WindowDescriptor descriptor;

    public WindowingModule()
        : this(DefaultDescriptor)
    {
    }

    public WindowingModule(WindowDescriptor descriptor)
    {
        this.descriptor = descriptor;
    }

    public static WindowDescriptor DefaultDescriptor { get; } = new()
    {
        Title = "FoxEngine",
        Width = 1280,
        Height = 720,
        Mode = WindowMode.Windowed,
        Resizable = true,
        Visible = true
    };

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.windowing"),
        Name = "FoxEngine Windowing",
        Provides =
        [
            new CapabilityDescriptor
            {
                Id = Capabilities.Windowing,
                ContractType = typeof(IWindowSystem),
                Name = "Windowing"
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        registry.Register<IWindowSystem>(Capabilities.Windowing, windowSystem);
    }

    public override ValueTask InitializeAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        windowSystem.CreateWindow(descriptor with
        {
            Visible = !context.IsHeadless
        });

        return ValueTask.CompletedTask;
    }

    public void Update(in EngineTime time)
    {
        windowSystem.PollEvents();
    }

    public override ValueTask DisposeAsync()
    {
        windowSystem.DestroyAll();
        return ValueTask.CompletedTask;
    }
}
