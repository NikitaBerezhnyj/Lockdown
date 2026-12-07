using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ControlRow : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text valueText;

    public Button Button => button;

    public void Set(string actionName, string binding, bool canRebind)
    {
        nameText.text = actionName;
        valueText.text = binding;

        // Sticks and the mouse look cannot be rebound: no frame and dimmed text, so they read as plain info.
        float textAlpha = canRebind ? 1f : 0.5f;

        button.interactable = canRebind;
        button.image.enabled = canRebind;
        nameText.alpha = textAlpha;
        valueText.alpha = textAlpha;
    }

    public void SetBinding(string binding)
    {
        valueText.text = binding;
    }
}
