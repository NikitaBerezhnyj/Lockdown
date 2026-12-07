using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseScreen : MonoBehaviour
{
    [SerializeField] private InputManager inputManager;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private SettingsScreen settingsScreen;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;
    [SerializeField, SceneName] private string mainMenuScene;
    [SerializeField] private GameObject[] hudElements;

    private CursorLockMode _previousLockState;
    private bool _previousCursorVisible;

    public bool IsOpen => gameObject.activeSelf;

    private void OnEnable()
    {
        resumeButton.onClick.AddListener(Hide);
        settingsButton.onClick.AddListener(settingsScreen.Show);
        mainMenuButton.onClick.AddListener(OpenMainMenu);
        quitButton.onClick.AddListener(Quit);
    }

    private void OnDisable()
    {
        resumeButton.onClick.RemoveListener(Hide);
        settingsButton.onClick.RemoveListener(settingsScreen.Show);
        mainMenuButton.onClick.RemoveListener(OpenMainMenu);
        quitButton.onClick.RemoveListener(Quit);
    }

    private void Update()
    {
        if (!settingsScreen.IsOpen && EventSystem.current.currentSelectedGameObject == null)
        {
            EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
        }
    }

    public void Show()
    {
        _previousLockState = Cursor.lockState;
        _previousCursorVisible = Cursor.visible;

        inputManager.enabled = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SetHudVisible(false);
        gameObject.SetActive(true);
        EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
    }

    public void Hide()
    {
        settingsScreen.Hide();
        EventSystem.current.SetSelectedGameObject(null);
        gameObject.SetActive(false);
        SetHudVisible(true);

        Cursor.lockState = _previousLockState;
        Cursor.visible = _previousCursorVisible;
        Time.timeScale = 1f;
        inputManager.enabled = true;
    }

    // Esc or B: one step back, from settings to the pause menu, then to the game.
    public void GoBack()
    {
        if (settingsScreen.IsOpen)
        {
            settingsScreen.GoBack();
        }
        else
        {
            Hide();
        }
    }

    private void SetHudVisible(bool isVisible)
    {
        foreach (GameObject element in hudElements)
        {
            element.SetActive(isVisible);
        }
    }

    private void OpenMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }

    private void Quit()
    {
        Application.Quit();
    }
}
