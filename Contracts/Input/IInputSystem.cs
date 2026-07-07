using FoxEngine.Contracts.Capabilities;
using FoxEngine.Types;

namespace FoxEngine.Contracts.Input;

public interface IInputSystem : IEngineCapability
{
    InputFrame CurrentFrame { get; }

    bool WasPressed(InputActionId action);

    bool IsHeld(InputActionId action);

    bool WasReleased(InputActionId action);

    float GetAxis(InputActionId action);

    Vec2 GetAxis2D(InputActionId action);

    Vec2 MousePosition { get; }

    Vec2 MouseDelta { get; }

    float MouseWheelDelta { get; }

    bool WasMousePressed(MouseButton button);

    bool IsMouseHeld(MouseButton button);

    bool WasMouseReleased(MouseButton button);

    bool WasControllerPressed(int controllerIndex, ControllerButton button);

    bool IsControllerHeld(int controllerIndex, ControllerButton button);

    bool WasControllerReleased(int controllerIndex, ControllerButton button);

    float GetControllerAxis(int controllerIndex, ControllerAxis axis);
}
