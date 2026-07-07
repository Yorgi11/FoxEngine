using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Input;
using FoxEngine.Contracts.Modules;
using FoxEngine.Contracts.Runtime;
using FoxEngine.Contracts.Windowing;
using FoxEngine.Runtime;

namespace FoxEngine.Input;

public sealed class InputModule : EngineModuleBase, IUpdateSystem
{
    private readonly InputSystem inputSystem = new();

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.input"),
        Name = "FoxEngine Input",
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
                Id = Capabilities.Input,
                ContractType = typeof(IInputSystem),
                Name = "Input"
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        registry.Register<IInputSystem>(Capabilities.Input, inputSystem);
    }

    public override ValueTask InitializeAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        IWindowSystem windowing = context.Capabilities.GetRequired<IWindowSystem>(Capabilities.Windowing);
        inputSystem.BindWindowing(windowing);
        Input.Bind(inputSystem);
        return ValueTask.CompletedTask;
    }

    public void Update(in EngineTime time)
    {
        inputSystem.BeginFrame(time);
    }
}
