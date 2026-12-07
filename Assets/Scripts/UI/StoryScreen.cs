using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StoryScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text storyText;
    [SerializeField, TextArea(3, 10)] private string[] pages;
    [SerializeField, Min(0.001f)] private float characterDelay = 0.04f;
    [SerializeField] private AudioClip[] keySounds;
    [SerializeField] private Image continueDot;
    [SerializeField] private TMP_Text skipHint;
    [SerializeField] private Image skipRing;
    [SerializeField, SceneName] private string nextSceneName = "Level1";

    private const float KeySoundInterval = 0.14f;
    private const float SkipHoldTime = 1f;
    private const float HintAlpha = 0.4f;
    private const float ScrollSpeed = 8f;

    private float _nextKeySoundTime;
    private float _skipHeldTime;

    private IEnumerator Start()
    {
        storyText.text = "";
        storyText.maxVisibleCharacters = 0;
        continueDot.gameObject.SetActive(false);
        skipHint.gameObject.SetActive(false);
        skipHint.alpha = HintAlpha;

        foreach (string page in pages)
        {
            yield return TypePage(Localization.Get(page));

            // The hints appear only once a page is fully typed.
            continueDot.gameObject.SetActive(true);
            skipHint.gameObject.SetActive(true);
            yield return new WaitUntil(IsConfirmPressed);
            continueDot.gameObject.SetActive(false);
        }

        SceneManager.LoadScene(nextSceneName);
    }

    private void OnEnable()
    {
        LastUsedDevice.Changed += RefreshHints;
        Localization.Changed += RefreshHints;
        RefreshHints();
    }

    private void OnDisable()
    {
        LastUsedDevice.Changed -= RefreshHints;
        Localization.Changed -= RefreshHints;
    }

    private void Update()
    {
        // The dot slowly pulses so it is clear the game is waiting.
        Color color = continueDot.color;
        color.a = Mathf.Lerp(0.2f, 0.8f, Mathf.PingPong(Time.time, 1f));
        continueDot.color = color;

        ScrollToLastVisibleLine();

        // Holding E / X skips the whole story; the ring fills while held.
        _skipHeldTime = IsSkipHeld() ? _skipHeldTime + Time.deltaTime : 0f;
        skipRing.fillAmount = _skipHeldTime / SkipHoldTime;

        if (_skipHeldTime >= SkipHoldTime)
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }

    // When the story is taller than the screen, moves the text up so the line being typed stays visible.
    private void ScrollToLastVisibleLine()
    {
        TMP_TextInfo info = storyText.textInfo;
        int lastCharacter = Mathf.Min(storyText.maxVisibleCharacters, info.characterCount) - 1;

        float targetOffset = 0f;

        if (lastCharacter >= 0)
        {
            float visibleBottom = storyText.rectTransform.rect.yMin + storyText.margin.w;
            float lastLineBottom = info.lineInfo[info.characterInfo[lastCharacter].lineNumber].descender;
            targetOffset = Mathf.Max(0f, visibleBottom - lastLineBottom);
        }

        Vector2 position = storyText.rectTransform.anchoredPosition;
        position.y = Mathf.Lerp(position.y, targetOffset, ScrollSpeed * Time.deltaTime);
        storyText.rectTransform.anchoredPosition = position;
    }

    private void RefreshHints()
    {
        bool gamepad = LastUsedDevice.IsGamepad;

        // [Key] is a keyboard key, (Button) is a gamepad button.
        string key = gamepad ? "(X)" : "[E]";
        skipHint.text = $"{key} {Localization.Get("Skip")}";
    }

    private IEnumerator TypePage(string page)
    {
        string separator = "\n\n";
        bool hasPreviousText = !string.IsNullOrEmpty(storyText.text);
        int previousCharacterCount = storyText.textInfo.characterCount;

        storyText.text += (hasPreviousText ? separator : "") + page;
        storyText.ForceMeshUpdate();

        int totalCharacterCount = storyText.textInfo.characterCount;
        int newCharacterCount = totalCharacterCount - previousCharacterCount;

        float elapsed = 0f;

        while (storyText.maxVisibleCharacters < totalCharacterCount)
        {
            yield return null;

            if (IsConfirmPressed())
            {
                break;
            }

            elapsed += Time.deltaTime;

            int visibleNewCharacters = Mathf.FloorToInt(elapsed / characterDelay);
            storyText.maxVisibleCharacters = Mathf.Min(
                previousCharacterCount + visibleNewCharacters,
                totalCharacterCount
            );

            PlayKeySound();
        }

        storyText.maxVisibleCharacters = totalCharacterCount;

        yield return null;
    }

    private void PlayKeySound()
    {
        if (Time.time < _nextKeySoundTime)
        {
            return;
        }

        _nextKeySoundTime = Time.time + KeySoundInterval;
        Sound.Play(keySounds[Random.Range(0, keySounds.Length)]);
    }

    private static bool IsSkipHeld()
    {
        bool keyHeld = Keyboard.current != null && Keyboard.current.eKey.isPressed;
        bool buttonHeld = Gamepad.current != null && Gamepad.current.buttonWest.isPressed;

        return keyHeld || buttonHeld;
    }

    private static bool IsConfirmPressed()
    {
        bool keyPressed = Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame;
        bool mouseClicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        return keyPressed || mouseClicked || IsAnyGamepadButtonPressed();
    }

    private static bool IsAnyGamepadButtonPressed()
    {
        if (Gamepad.current == null)
        {
            return false;
        }

        foreach (InputControl control in Gamepad.current.allControls)
        {
            // Stick directions are buttons too, but stick drift must not turn the page.
            if (control is ButtonControl { wasPressedThisFrame: true } && control.parent is not StickControl)
            {
                return true;
            }
        }

        return false;
    }
}
