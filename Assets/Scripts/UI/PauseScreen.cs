using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseScreen : MonoBehaviour
{
    [SerializeField] private InputManager inputManager;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;
    [SerializeField, SceneName] private string mainMenuScene;

    private CursorLockMode _previousLockState;
    private bool _previousCursorVisible;

    public bool IsOpen => gameObject.activeSelf;

    private void OnEnable()
    {
        resumeButton.onClick.AddListener(Hide);
        mainMenuButton.onClick.AddListener(OpenMainMenu);
        quitButton.onClick.AddListener(Quit);
    }

    private void OnDisable()
    {
        resumeButton.onClick.RemoveListener(Hide);
        mainMenuButton.onClick.RemoveListener(OpenMainMenu);
        quitButton.onClick.RemoveListener(Quit);
    }

    private void Update()
    {
        // A gamepad can't navigate when nothing is selected (e.g. after a background click)
        if (EventSystem.current.currentSelectedGameObject == null)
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

        gameObject.SetActive(true);
        EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
    }

    public void Hide()
    {
        EventSystem.current.SetSelectedGameObject(null);
        gameObject.SetActive(false);

        Cursor.lockState = _previousLockState;
        Cursor.visible = _previousCursorVisible;
        Time.timeScale = 1f;
        inputManager.enabled = true;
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
