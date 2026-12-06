using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private SettingsScreen settingsScreen;
    [SerializeField] private Button quitButton;
    [SerializeField, SceneName] private string firstScene;

    private void OnEnable()
    {
        playButton.onClick.AddListener(Play);
        settingsButton.onClick.AddListener(settingsScreen.Show);
        quitButton.onClick.AddListener(Quit);
    }

    private void OnDisable()
    {
        playButton.onClick.RemoveListener(Play);
        settingsButton.onClick.RemoveListener(settingsScreen.Show);
        quitButton.onClick.RemoveListener(Quit);
    }

    private void Update()
    {
        if (settingsScreen.IsOpen && IsCancelPressed())
        {
            settingsScreen.Hide();
        }
    }

    private static bool IsCancelPressed()
    {
        return Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame;
    }

    private void Play()
    {
        GameSession.StartNewRun();
        SceneManager.LoadScene(firstScene);
    }

    private void Quit()
    {
        Application.Quit();
    }
}
