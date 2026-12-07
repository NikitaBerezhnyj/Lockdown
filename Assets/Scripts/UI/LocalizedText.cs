using TMPro;
using UnityEngine;

// Translates a fixed label. The text written in the editor is the key.
[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    private TMP_Text _text;
    private string _key;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
        _key = _text.text;
    }

    private void OnEnable()
    {
        Localization.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        Localization.Changed -= Refresh;
    }

    private void Refresh()
    {
        _text.text = Localization.Get(_key);
    }
}
