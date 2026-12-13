using UnityEngine;
using UnityEngine.InputSystem;

public static class ControlSettings
{
    private const string BindingsKey = "InputBindings";

    // Used only to show the current keys; rebuilt after every change.
    private static InputSystem _displayInput;

    public static void Load(InputActionAsset asset)
    {
        asset.RemoveAllBindingOverrides();

        string json = PlayerPrefs.GetString(BindingsKey, string.Empty);

        if (!string.IsNullOrEmpty(json))
        {
            asset.LoadBindingOverridesFromJson(json);
        }
    }

    public static void Save(InputActionAsset asset)
    {
        PlayerPrefs.SetString(BindingsKey, asset.SaveBindingOverridesAsJson());

        _displayInput?.Dispose();
        _displayInput = null;
    }

    public static bool IsForDevice(string path, bool isGamepad)
    {
        if (isGamepad)
        {
            return path.StartsWith("<Gamepad>");
        }

        return path.StartsWith("<Keyboard>") || path.StartsWith("<Mouse>") || path.StartsWith("<Pointer>");
    }

    // [E] is a key, (Y) is a gamepad button.
    public static string GetHint(string actionName)
    {
        bool isGamepad = LastUsedDevice.IsGamepad;
        string key = GetBindingText(actionName, isGamepad);

        return isGamepad ? $"({key})" : $"[{key}]";
    }

    // The key or button that triggers an action on the device the player is using, e.g. "E" or "Y".
    public static string GetBindingText(string actionName, bool isGamepad)
    {
        if (_displayInput == null)
        {
            _displayInput = new InputSystem();
            Load(_displayInput.asset);
        }

        InputAction action = _displayInput.asset.FindAction("Player/" + actionName);

        for (int index = 0; index < action.bindings.Count; index++)
        {
            InputBinding binding = action.bindings[index];

            if (!binding.isComposite && IsForDevice(binding.path, isGamepad))
            {
                return binding.isPartOfComposite
                    ? GetDirectionsText(action, isGamepad)
                    : GetBindingText(action, index);
            }
        }

        return string.Empty;
    }

    // Keys that move in four directions are shown together, e.g. "WASD".
    private static string GetDirectionsText(InputAction action, bool isGamepad)
    {
        string text = string.Empty;

        foreach (string direction in new[] { "up", "left", "down", "right" })
        {
            for (int index = 0; index < action.bindings.Count; index++)
            {
                InputBinding binding = action.bindings[index];

                if (binding.isPartOfComposite
                    && string.Equals(binding.name, direction, System.StringComparison.OrdinalIgnoreCase)
                    && IsForDevice(binding.path, isGamepad))
                {
                    text += GetBindingText(action, index);
                    break;
                }
            }
        }

        return text;
    }

    public static string GetBindingText(InputAction action, int bindingIndex)
    {
        InputBinding binding = action.bindings[bindingIndex];

        if (binding.path.EndsWith("/delta"))
        {
            return Localization.Get("Mouse");
        }

        // Keys are named by their place on a QWERTY keyboard whatever layout is active (W, not Ц).
        if (binding.path.StartsWith("<Keyboard>"))
        {
            return InputControlPath.ToHumanReadableString(binding.effectivePath, InputControlPath.HumanReadableStringOptions.OmitDevice);
        }

        return Localization.Get(action.GetBindingDisplayString(bindingIndex, InputBinding.DisplayStringOptions.DontIncludeInteractions));
    }
}
