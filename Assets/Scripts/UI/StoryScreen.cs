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
    [SerializeField] private string nextSceneName = "Level1";

    private IEnumerator Start()
    {
        foreach (string page in pages)
        {
            yield return TypePage(page);
            yield return new WaitUntil(IsConfirmPressed);
        }

        SceneManager.LoadScene(nextSceneName);
    }

    private IEnumerator TypePage(string page)
    {
        storyText.text = page;
        storyText.maxVisibleCharacters = 0;
        storyText.ForceMeshUpdate();

        int characterCount = storyText.textInfo.characterCount;
        float elapsed = 0f;

        while (storyText.maxVisibleCharacters < characterCount)
        {
            yield return null;

            if (IsConfirmPressed())
            {
                break;
            }

            elapsed += Time.deltaTime;
            storyText.maxVisibleCharacters = Mathf.FloorToInt(elapsed / characterDelay);
        }

        storyText.maxVisibleCharacters = characterCount;

        // So the press that skipped typing doesn't also advance the page
        yield return null;
    }

    private static bool IsConfirmPressed()
    {
        bool keyPressed = Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame;
        bool mouseClicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool gamepadPressed = Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame;

        return keyPressed || mouseClicked || gamepadPressed;
    }
}