using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Graphics;
using FoxEngine.Contracts.Modules;

namespace FoxEngine.UI.Renderer2D;

public sealed class UiRenderer2DAdapterModule : EngineModuleBase
{
    private readonly UiRenderer2DDrawBackend backend = new();

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.ui.renderer2D"),
        Name = "FoxEngine UI Renderer2D Adapter",
        Provides =
        [
            new CapabilityDescriptor
            {
                Id = Capabilities.UiDrawBackend,
                ContractType = typeof(IUiDrawBackend),
                Name = "Renderer2D UI Draw Backend"
            }
        ],
        Requires =
        [
            new CapabilityRequirement
            {
                CapabilityId = Capabilities.Renderer2D,
                ContractType = typeof(IRenderer2D),
                Kind = RequirementKind.Required
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        registry.Register<IUiDrawBackend>(Capabilities.UiDrawBackend, backend);
    }

    public override ValueTask InitializeAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        backend.BindRenderer(context.Capabilities.GetRequired<IRenderer2D>(Capabilities.Renderer2D));
        return ValueTask.CompletedTask;
    }
}
