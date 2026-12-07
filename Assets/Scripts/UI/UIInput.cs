using UnityEngine.InputSystem;

public static class UIInput
{
    public static bool IsCancelPressed()
    {
        bool escapePressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool backPressed = Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame;

        return escapePressed || backPressed;
    }
}
