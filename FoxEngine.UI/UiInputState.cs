using FoxEngine.Contracts.Input;

namespace FoxEngine.UI;

public readonly record struct UiInputState
{
    public Vec2 MousePosition { get; init; }
    public Vec2 MouseDelta { get; init; }
    public float MouseWheelDelta { get; init; }
    public bool LeftPressed { get; init; }
    public bool LeftHeld { get; init; }
    public bool LeftReleased { get; init; }
    public bool RightPressed { get; init; }
    public bool RightHeld { get; init; }
    public bool RightReleased { get; init; }

    public static UiInputState FromInput(IInputSystem? input)
    {
        if (input is null)
            return default;

        return new UiInputState
        {
            MousePosition = input.MousePosition,
            MouseDelta = input.MouseDelta,
            MouseWheelDelta = input.MouseWheelDelta,
            LeftPressed = input.WasMousePressed(MouseButton.Left),
            LeftHeld = input.IsMouseHeld(MouseButton.Left),
            LeftReleased = input.WasMouseReleased(MouseButton.Left),
            RightPressed = input.WasMousePressed(MouseButton.Right),
            RightHeld = input.IsMouseHeld(MouseButton.Right),
            RightReleased = input.WasMouseReleased(MouseButton.Right)
        };
    }
}
