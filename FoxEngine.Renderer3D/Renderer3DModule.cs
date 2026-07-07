using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Graphics;
using FoxEngine.Contracts.Modules;
using FoxEngine.Contracts.Windowing;
using FoxEngine.Runtime;

namespace FoxEngine.Renderer3D;

public sealed class Renderer3DModule : EngineModuleBase
{
    private Renderer3D? renderer;
    private IWindowSystem? windowSystem;

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.renderer3D"),
        Name = "FoxEngine Renderer3D",
        Requires =
        [
            new CapabilityRequirement
            {
                CapabilityId = Capabilities.Windowing,
                ContractType = typeof(IWindowSystem),
                Kind = RequirementKind.Required
            }
        ],
        Provides =
        [
            new CapabilityDescriptor
            {
                Id = Capabilities.Renderer3D,
                ContractType = typeof(IRenderer3D),
                Name = "Renderer3D"
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        renderer = new Renderer3D(NullEngineLogger.Instance);
        registry.Register<IRenderer3D>(Capabilities.Renderer3D, renderer);
    }

    public override ValueTask InitializeAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        if (renderer is null)
            throw new InvalidOperationException("Renderer3D capability was not registered.");

        windowSystem = context.Capabilities.GetRequired<IWindowSystem>(Capabilities.Windowing);
        windowSystem.Resized += OnWindowResized;
        NativeWindowHandle nativeWindow = windowSystem.GetNativeHandle(windowSystem.MainWindow);
        renderer.Initialize(new GdiSoftwareGraphicsDevice3D(nativeWindow, windowSystem.State.Width, windowSystem.State.Height));
        return ValueTask.CompletedTask;
    }

    public override ValueTask StopAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        if (windowSystem is not null)
            windowSystem.Resized -= OnWindowResized;
        return ValueTask.CompletedTask;
    }

    public override ValueTask DisposeAsync()
    {
        renderer?.Dispose();
        return ValueTask.CompletedTask;
    }

    private static void OnWindowResized(WindowResizeEvent resizeEvent)
    {
    }
}
