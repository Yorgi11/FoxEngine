namespace FoxEngine.Contracts.Capabilities;

public static class Capabilities
{
    public static readonly CapabilityId Input = new("fxe.input");
    public static readonly CapabilityId Windowing = new("fxe.windowing");

    public static readonly CapabilityId Renderer2D = new("fxe.renderer2D");
    public static readonly CapabilityId Renderer3D = new("fxe.renderer3D");
    public static readonly CapabilityId Ui = new("fxe.ui");
    public static readonly CapabilityId UiDrawBackend = new("fxe.ui.drawBackend");

    public static readonly CapabilityId ECS = new("fxe.ecs");
    public static readonly CapabilityId GameObjects = new("fxe.gameObjects");

    public static readonly CapabilityId Collision2D = new("fxe.collision2D");
    public static readonly CapabilityId Collision3D = new("fxe.collision3D");

    public static readonly CapabilityId Physics2D = new("fxe.physics2D");
    public static readonly CapabilityId Physics3D = new("fxe.physics3D");

    public static readonly CapabilityId Particles2D = new("fxe.particles2D");
    public static readonly CapabilityId Particles3D = new("fxe.particles3D");

    public static readonly CapabilityId Networking = new("fxe.networking");
    public static readonly CapabilityId NetworkingSimple = new("fxe.networking.simple");

    public static readonly CapabilityId Server = new("fxe.server");
    public static readonly CapabilityId ServerSimple = new("fxe.server.simple");
}
