using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Graphics;
using FoxEngine.Contracts.Input;
using FoxEngine.Contracts.Modules;

namespace FoxEngine.UI;

public sealed class UiModule : EngineModuleBase
{
    private readonly UiSystem system = new();

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.ui"),
        Name = "FoxEngine UI",
        Provides =
        [
            new CapabilityDescriptor
            {
                Id = Capabilities.Ui,
                ContractType = typeof(IUiSystem),
                Name = "FoxEngine UI"
            }
        ],
        Requires =
        [
            new CapabilityRequirement
            {
                CapabilityId = Capabilities.UiDrawBackend,
                ContractType = typeof(IUiDrawBackend),
                Kind = RequirementKind.Required
            }
        ],
        Optional =
        [
            new CapabilityRequirement
            {
                CapabilityId = Capabilities.Input,
                ContractType = typeof(IInputSystem),
                Kind = RequirementKind.Optional
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        registry.Register<IUiSystem>(Capabilities.Ui, system);
    }

    public override ValueTask InitializeAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        system.BindBackend(context.Capabilities.GetRequired<IUiDrawBackend>(Capabilities.UiDrawBackend));
        if (context.Capabilities.TryGet<IInputSystem>(Capabilities.Input, out IInputSystem? input))
            system.BindInput(input);

        Ui.Bind(system);
        return ValueTask.CompletedTask;
    }
}
