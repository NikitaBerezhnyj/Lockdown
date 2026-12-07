using TMPro;
using UnityEngine;

// The look and sounds of the whole UI in one asset. Elements take it through ThemedElement.
[CreateAssetMenu(menuName = "Game/UI Theme", fileName = "UITheme")]
public class UITheme : ScriptableObject
{
    [Header("Text")]
    public TMP_FontAsset titleFont;
    public TMP_FontAsset textFont;
    public Color textColor = Color.white;
    public float logoSize = 112f;
    public float titleSize = 72f;
    public float labelSize = 30f;

    [Header("Cyrillic")]
    [Tooltip("Stands in for the Cyrillic letters the title font does not have.")]
    public Font titleCyrillicFont;
    [Tooltip("Stands in for the Cyrillic letters the text font does not have.")]
    public Font textCyrillicFont;

    [Header("Buttons")]
    public Vector2 buttonSize = new Vector2(360f, 60f);
    public Sprite button;
    public Sprite buttonSelected;
    public Sprite buttonPressed;
    public AudioClip selectSound;
    public AudioClip clickSound;

    [Header("Backgrounds")]
    public Sprite screen;
    public Sprite panel;

    [Header("Bars")]
    public Sprite bar;
    public Sprite barHandle;
    public Color barFillColor = Color.red;

    public void AddCyrillicFallbacks()
    {
        AddFallback(titleFont, titleCyrillicFont);
        AddFallback(textFont, textCyrillicFont);
    }

    private static void AddFallback(TMP_FontAsset font, Font fallbackSource)
    {
        font.fallbackFontAssetTable.RemoveAll(fallback => fallback == null);

        if (!font.fallbackFontAssetTable.Exists(fallback => fallback.sourceFontFile == fallbackSource))
        {
            font.fallbackFontAssetTable.Add(TMP_FontAsset.CreateFontAsset(fallbackSource));
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        UnityEditor.EditorApplication.delayCall += RefreshOpenScenes;
    }

    private static void RefreshOpenScenes()
    {
        foreach (ThemedElement element in Resources.FindObjectsOfTypeAll<ThemedElement>())
        {
            if (!UnityEditor.EditorUtility.IsPersistent(element))
            {
                element.Apply();
            }
        }
    }
#endif
}
