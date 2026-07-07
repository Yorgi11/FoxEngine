using FoxEngine.Contracts.Graphics;

namespace FoxEngine.Runtime;

public abstract class FoxGame
{
    public GameContext Context { get; private set; } = GameContext.Empty;

    public void BindContext(GameContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public virtual void OnExist() { }
    public virtual void OnEnable() { }
    public virtual void OnFirstUpdate() { }
    public virtual void OnUpdate() { }
    public virtual void OnFixedUpdate() { }
    public virtual void OnRender(IRenderer2D renderer) { }
    public virtual void OnRender3D(IRenderer3D renderer) { }
    public virtual void OnDisable() { }
    public virtual void OnDestroy() { }
}
