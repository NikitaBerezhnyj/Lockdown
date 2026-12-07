using TMPro;
using UnityEngine;

public class InteractionPrompt : MonoBehaviour
{
    [SerializeField] private TMP_Text promptText;

    private string _message;

    public void Show(string message)
    {
        _message = message;
        gameObject.SetActive(true);
        Refresh();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void Awake()
    {
        Hide();
    }

    private void OnEnable()
    {
        LastUsedDevice.Changed += Refresh;
    }

    private void OnDisable()
    {
        LastUsedDevice.Changed -= Refresh;
    }

    // Shows the key the player actually uses: their rebound key, or the gamepad button.
    private void Refresh()
    {
        string key = ControlSettings.GetBindingText("Interact", LastUsedDevice.IsGamepad);

        // [E] is a key, (Y) is a gamepad button.
        string hint = LastUsedDevice.IsGamepad ? $"({key})" : $"[{key}]";
        promptText.text = $"{hint} {_message}";
    }
}