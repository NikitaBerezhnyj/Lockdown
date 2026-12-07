using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

// Remembers whether the player last pressed a gamepad button or a keyboard/mouse button.
public static class LastUsedDevice
{
    private static IDisposable _subscription;

    public static event Action Changed;

    public static bool IsGamepad { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Start()
    {
        _subscription?.Dispose();
        _subscription = UnityEngine.InputSystem.InputSystem.onAnyButtonPress.Call(OnButtonPressed);
    }

    private static void OnButtonPressed(InputControl control)
    {
        bool isGamepad = control.device is Gamepad;

        if (isGamepad != IsGamepad)
        {
            IsGamepad = isGamepad;
            Changed?.Invoke();
        }
    }
}
