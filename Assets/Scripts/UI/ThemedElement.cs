using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[ExecuteAlways]
public class ThemedElement : MonoBehaviour, IPointerEnterHandler, ISelectHandler
{
    private enum Style
    {
        Logo,
        Title,
        Label,
        Body,
        Button,
        Screen,
        Panel,
        Bar,
        BarFill,
        BarHandle
    }

    [SerializeField] private UITheme theme;
    [SerializeField] private Style style;

    private bool HasSounds => style == Style.Button && Application.isPlaying;

    private void OnEnable()
    {
        Apply();

        if (HasSounds)
        {
            GetComponent<Button>().onClick.AddListener(PlayClick);
        }
    }

    private void OnDisable()
    {
        if (HasSounds)
        {
            GetComponent<Button>().onClick.RemoveListener(PlayClick);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        PlaySelect();
    }

    public void OnSelect(BaseEventData eventData)
    {
        // Only when the player moves the selection, not when a screen sets it.
        if (eventData is AxisEventData)
        {
            PlaySelect();
        }
    }

    private void PlaySelect()
    {
        if (HasSounds)
        {
            Sound.Play(theme.selectSound);
        }
    }

    private void PlayClick()
    {
        Sound.Play(theme.clickSound);
    }

    public void Apply()
    {
        if (theme == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            theme.AddCyrillicFallbacks();
        }

        switch (style)
        {
            case Style.Logo:
                ApplyText(theme.titleFont, theme.logoSize);
                break;
            case Style.Title:
                ApplyText(theme.titleFont, theme.titleSize);
                break;
            case Style.Label:
                ApplyText(theme.textFont, theme.labelSize);
                break;
            case Style.Body:
                GetComponent<TMP_Text>().font = theme.textFont;
                break;
            case Style.Button:
                ApplyButton();
                break;
            case Style.Screen:
                ApplySprite(theme.screen);
                break;
            case Style.Panel:
                ApplySprite(theme.panel);
                break;
            case Style.Bar:
                ApplySprite(theme.bar);
                break;
            case Style.BarFill:
                GetComponent<Image>().color = theme.barFillColor;
                break;
            case Style.BarHandle:
                ApplySprite(theme.barHandle);
                break;
        }
    }

    private void ApplyText(TMP_FontAsset font, float size)
    {
        TMP_Text text = GetComponent<TMP_Text>();
        text.font = font;
        text.fontSize = size;
        text.color = theme.textColor;
    }

    private void ApplyButton()
    {
        ApplySprite(theme.button);
        ((RectTransform)transform).sizeDelta = theme.buttonSize;

        Button button = GetComponent<Button>();
        button.transition = Selectable.Transition.SpriteSwap;
        button.spriteState = new SpriteState
        {
            highlightedSprite = theme.buttonSelected,
            selectedSprite = theme.buttonSelected,
            pressedSprite = theme.buttonPressed
        };
    }

    private void ApplySprite(Sprite sprite)
    {
        Image image = GetComponent<Image>();
        image.sprite = sprite;
        image.type = Image.Type.Sliced;
    }
}
