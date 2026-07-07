using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Collision;
using FoxEngine.Contracts.Modules;

namespace FoxEngine.Collision;

public sealed class Collision2DModule : EngineModuleBase
{
    private readonly Collision2DSystem collision = new();

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.collision2D"),
        Name = "FoxEngine Collision2D",
        Provides =
        [
            new CapabilityDescriptor
            {
                Id = Capabilities.Collision2D,
                ContractType = typeof(ICollision2D),
                Name = "Collision2D"
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        registry.Register<ICollision2D>(Capabilities.Collision2D, collision);
    }

    public override ValueTask InitializeAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        Collision2D.Bind(collision);
        return ValueTask.CompletedTask;
    }
}
