using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Graphics;
using FoxEngine.Contracts.Modules;
using FoxEngine.Contracts.Windowing;
using FoxEngine.Runtime;

namespace FoxEngine.Renderer2D;

public sealed class Renderer2DModule : EngineModuleBase
{
    private Renderer2D? renderer;
    private IWindowSystem? windowSystem;

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.renderer2D"),
        Name = "FoxEngine Renderer2D",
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
                Id = Capabilities.Renderer2D,
                ContractType = typeof(IRenderer2D),
                Name = "Renderer2D"
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        renderer = new Renderer2D(NullEngineLogger.Instance);
        registry.Register<IRenderer2D>(Capabilities.Renderer2D, renderer);
    }

    public override ValueTask InitializeAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        if (renderer is null)
            throw new InvalidOperationException("Renderer2D capability was not registered.");

        windowSystem = context.Capabilities.GetRequired<IWindowSystem>(Capabilities.Windowing);
        windowSystem.Resized += OnWindowResized;
        NativeWindowHandle nativeWindow = windowSystem.GetNativeHandle(windowSystem.MainWindow);
        renderer.Initialize(new GdiGraphicsDevice2D(nativeWindow, windowSystem.State.Width, windowSystem.State.Height));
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

    private void OnWindowResized(WindowResizeEvent resizeEvent)
    {
        // The GDI backend draws to the window DC directly, so resize is handled by the next Begin clear.
    }
}
