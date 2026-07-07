using System.Runtime.InteropServices;
using FoxEngine.Contracts;
using FoxEngine.Contracts.Capabilities;
using FoxEngine.Contracts.Input;
using FoxEngine.Contracts.Runtime;
using FoxEngine.Contracts.Windowing;
using FoxEngine.Windowing;

namespace FoxEngine.Input;

public sealed class InputSystem : IInputSystem
{
    private readonly InputActionMap actionMap;
    private InputSnapshot previous = new();
    private InputSnapshot current = new();
    private WindowSystem? windowing;

    public CapabilityId CapabilityId => Capabilities.Input;
    public InputFrame CurrentFrame { get; private set; }
    public Vec2 MousePosition => current.MousePosition;
    public Vec2 MouseDelta => current.MouseDelta;
    public float MouseWheelDelta => current.MouseWheelDelta;

    public InputSystem()
    {
        actionMap = new InputActionMap();
        actionMap.AddAxis2D(Input.iaction.move, KeyCode.A, KeyCode.D, KeyCode.S, KeyCode.W);
        actionMap.AddButton(Input.iaction.fire, MouseButton.Left);
        actionMap.AddButton(Input.iaction.fire, KeyCode.Space);
    }

    public void BindWindowing(IWindowSystem windowing)
    {
        this.windowing = windowing as WindowSystem;
    }

    public void BeginFrame(EngineTime time)
    {
        previous = current;
        current = new InputSnapshot
        {
            Frame = new InputFrame
            {
                FrameIndex = time.FrameIndex,
                TimestampSeconds = time.TotalSeconds
            },
            MousePosition = windowing?.MousePosition ?? previous.MousePosition,
            MouseDelta = windowing?.MouseDelta ?? Vec2.Zero,
            MouseWheelDelta = windowing?.MouseWheelDelta ?? 0.0f
        };

        foreach (KeyCode key in Enum.GetValues<KeyCode>())
        {
            if (key != KeyCode.Unknown)
                current.KeysDown[key] = IsKeyDown(key);
        }

        foreach (MouseButton button in Enum.GetValues<MouseButton>())
            current.MouseButtonsDown[button] = IsMouseButtonDown(button);

        CurrentFrame = current.Frame;
    }

    public bool WasPressed(InputActionId action)
    {
        return actionMap.GetButtonKeys(action).Any(WasKeyPressed) ||
               actionMap.GetButtonMouse(action).Any(WasMousePressed);
    }

    public bool IsHeld(InputActionId action)
    {
        return actionMap.GetButtonKeys(action).Any(IsKeyHeld) ||
               actionMap.GetButtonMouse(action).Any(IsMouseHeld);
    }

    public bool WasReleased(InputActionId action)
    {
        return actionMap.GetButtonKeys(action).Any(WasKeyReleased) ||
               actionMap.GetButtonMouse(action).Any(WasMouseReleased);
    }

    public float GetAxis(InputActionId action)
    {
        if (!actionMap.TryGetAxis(action, out var axis))
            return IsHeld(action) ? 1.0f : 0.0f;

        float value = 0.0f;
        if (IsKeyHeld(axis.Negative))
            value -= 1.0f;
        if (IsKeyHeld(axis.Positive))
            value += 1.0f;
        return value;
    }

    public Vec2 GetAxis2D(InputActionId action)
    {
        if (!actionMap.TryGetAxis2D(action, out var axis))
            return Vec2.Zero;

        Vec2 value = Vec2.Zero;
        if (IsKeyHeld(axis.Left))
            value.x -= 1.0f;
        if (IsKeyHeld(axis.Right))
            value.x += 1.0f;
        if (IsKeyHeld(axis.Down))
            value.y += 1.0f;
        if (IsKeyHeld(axis.Up))
            value.y -= 1.0f;
        return value.LengthSquared > 1.0f ? value.Normalized : value;
    }

    public bool WasMousePressed(MouseButton button) => IsDown(current, button) && !IsDown(previous, button);
    public bool IsMouseHeld(MouseButton button) => IsDown(current, button);
    public bool WasMouseReleased(MouseButton button) => !IsDown(current, button) && IsDown(previous, button);

    public bool WasControllerPressed(int controllerIndex, ControllerButton button) => false;
    public bool IsControllerHeld(int controllerIndex, ControllerButton button) => false;
    public bool WasControllerReleased(int controllerIndex, ControllerButton button) => false;
    public float GetControllerAxis(int controllerIndex, ControllerAxis axis) => 0.0f;

    private bool WasKeyPressed(KeyCode key) => IsDown(current, key) && !IsDown(previous, key);
    private bool IsKeyHeld(KeyCode key) => IsDown(current, key);
    private bool WasKeyReleased(KeyCode key) => !IsDown(current, key) && IsDown(previous, key);

    private static bool IsDown(InputSnapshot snapshot, KeyCode key)
    {
        return snapshot.KeysDown.TryGetValue(key, out bool down) && down;
    }

    private static bool IsDown(InputSnapshot snapshot, MouseButton button)
    {
        return snapshot.MouseButtonsDown.TryGetValue(button, out bool down) && down;
    }

    private static bool IsKeyDown(KeyCode key)
    {
        int virtualKey = ToVirtualKey(key);
        return virtualKey != 0 && (GetAsyncKeyState(virtualKey) & 0x8000) != 0;
    }

    private static bool IsMouseButtonDown(MouseButton button)
    {
        return (GetAsyncKeyState(ToVirtualMouseButton(button)) & 0x8000) != 0;
    }

    private static int ToVirtualKey(KeyCode key)
    {
        return key switch
        {
            >= KeyCode.A and <= KeyCode.Z => 'A' + (key - KeyCode.A),
            >= KeyCode.Digit0 and <= KeyCode.Digit9 => '0' + (key - KeyCode.Digit0),
            KeyCode.Space => 0x20,
            KeyCode.Enter => 0x0D,
            KeyCode.Escape => 0x1B,
            KeyCode.Tab => 0x09,
            KeyCode.Backspace => 0x08,
            KeyCode.LeftShift => 0xA0,
            KeyCode.RightShift => 0xA1,
            KeyCode.LeftCtrl => 0xA2,
            KeyCode.RightCtrl => 0xA3,
            KeyCode.LeftAlt => 0xA4,
            KeyCode.RightAlt => 0xA5,
            KeyCode.UpArrow => 0x26,
            KeyCode.DownArrow => 0x28,
            KeyCode.LeftArrow => 0x25,
            KeyCode.RightArrow => 0x27,
            _ => 0
        };
    }

    private static int ToVirtualMouseButton(MouseButton button)
    {
        return button switch
        {
            MouseButton.Left => 0x01,
            MouseButton.Right => 0x02,
            MouseButton.Middle => 0x04,
            MouseButton.X1 => 0x05,
            MouseButton.X2 => 0x06,
            _ => 0
        };
    }

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int virtualKey);
}
