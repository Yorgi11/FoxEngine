using FoxEngine.Contracts.Input;

namespace FoxEngine.Input;

public sealed class InputActionMap
{
    private readonly Dictionary<InputActionId, List<KeyCode>> buttonKeys = new();
    private readonly Dictionary<InputActionId, List<MouseButton>> buttonMouse = new();
    private readonly Dictionary<InputActionId, (KeyCode Negative, KeyCode Positive)> axes = new();
    private readonly Dictionary<InputActionId, (KeyCode Left, KeyCode Right, KeyCode Down, KeyCode Up)> axes2D = new();

    public void AddButton(InputActionId action, KeyCode key)
    {
        if (!buttonKeys.TryGetValue(action, out List<KeyCode>? keys))
            buttonKeys[action] = keys = new List<KeyCode>();
        keys.Add(key);
    }

    public void AddButton(InputActionId action, MouseButton button)
    {
        if (!buttonMouse.TryGetValue(action, out List<MouseButton>? buttons))
            buttonMouse[action] = buttons = new List<MouseButton>();
        buttons.Add(button);
    }

    public void AddAxis(InputActionId action, KeyCode negative, KeyCode positive)
    {
        axes[action] = (negative, positive);
    }

    public void AddAxis2D(InputActionId action, KeyCode left, KeyCode right, KeyCode down, KeyCode up)
    {
        axes2D[action] = (left, right, down, up);
    }

    internal IReadOnlyList<KeyCode> GetButtonKeys(InputActionId action)
    {
        return buttonKeys.TryGetValue(action, out List<KeyCode>? keys) ? keys : Array.Empty<KeyCode>();
    }

    internal IReadOnlyList<MouseButton> GetButtonMouse(InputActionId action)
    {
        return buttonMouse.TryGetValue(action, out List<MouseButton>? buttons) ? buttons : Array.Empty<MouseButton>();
    }

    internal bool TryGetAxis(InputActionId action, out (KeyCode Negative, KeyCode Positive) axis)
    {
        return axes.TryGetValue(action, out axis);
    }

    internal bool TryGetAxis2D(InputActionId action, out (KeyCode Left, KeyCode Right, KeyCode Down, KeyCode Up) axis)
    {
        return axes2D.TryGetValue(action, out axis);
    }
}
