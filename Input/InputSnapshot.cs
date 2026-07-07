using FoxEngine.Contracts.Input;

namespace FoxEngine.Input;

public sealed class InputSnapshot
{
    public InputFrame Frame { get; init; }
    public Dictionary<KeyCode, bool> KeysDown { get; } = new();
    public Dictionary<MouseButton, bool> MouseButtonsDown { get; } = new();
    public Vec2 MousePosition { get; set; }
    public Vec2 MouseDelta { get; set; }
    public float MouseWheelDelta { get; set; }
}
