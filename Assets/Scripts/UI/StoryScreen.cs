using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StoryScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text storyText;
    [SerializeField, TextArea(3, 10)] private string[] pages;
    [SerializeField, Min(0.001f)] private float characterDelay = 0.04f;
    [SerializeField] private AudioClip[] keySounds;
    [SerializeField, SceneName] private string nextSceneName = "Level1";

    private const float KeySoundInterval = 0.14f;

    private float _nextKeySoundTime;

    private IEnumerator Start()
    {
        storyText.text = "";
        storyText.maxVisibleCharacters = 0;

        foreach (string page in pages)
        {
            yield return TypePage(page);
            yield return new WaitUntil(IsConfirmPressed);
        }

        SceneManager.LoadScene(nextSceneName);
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

    private static bool IsConfirmPressed()
    {
        bool keyPressed = Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame;
        bool mouseClicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool gamepadPressed = Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame;

        return keyPressed || mouseClicked || gamepadPressed;
    }
}