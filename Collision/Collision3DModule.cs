using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Collision;
using FoxEngine.Contracts.Modules;

namespace FoxEngine.Collision;

public sealed class Collision3DModule : EngineModuleBase
{
    private readonly Collision3DSystem collision = new();

    public override ModuleDescriptor Descriptor { get; } = new()
    {
        Id = new ModuleId("fxe.module.collision3D"),
        Name = "FoxEngine Collision3D",
        Provides =
        [
            new CapabilityDescriptor
            {
                Id = Capabilities.Collision3D,
                ContractType = typeof(ICollision3D),
                Name = "Collision3D"
            }
        ]
    };

    public override void RegisterCapabilities(ICapabilityRegistry registry)
    {
        registry.Register<ICollision3D>(Capabilities.Collision3D, collision);
    }

    public override ValueTask InitializeAsync(IModuleContext context, CancellationToken cancellationToken)
    {
        Collision3D.Bind(collision);
        return ValueTask.CompletedTask;
    }

    public override ValueTask DisposeAsync()
    {
        collision.Dispose();
        return ValueTask.CompletedTask;
    }
}
