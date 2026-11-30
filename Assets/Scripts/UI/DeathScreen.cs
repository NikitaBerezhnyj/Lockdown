using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DeathScreen : MonoBehaviour
{
    [SerializeField] private Button restartButton;

    private void OnEnable()
    {
        restartButton.onClick.AddListener(Restart);
    }

    private void OnDisable()
    {
        restartButton.onClick.RemoveListener(Restart);
    }

    private void Update()
    {
        if (EventSystem.current.currentSelectedGameObject == null)
        {
            SelectRestartButton();
        }
    }

    public void Show()
    {
        gameObject.SetActive(true);
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SelectRestartButton();
    }

    private void SelectRestartButton()
    {
        EventSystem.current.SetSelectedGameObject(restartButton.gameObject);
    }

    private void Restart()
    {
        Time.timeScale = 1f;
        GameSession.RestartLevel();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}