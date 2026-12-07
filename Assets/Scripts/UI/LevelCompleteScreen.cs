using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelCompleteScreen : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private TMP_Text killsText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button nextButton;

    private string _nextScene;
    private LevelStats _stats;

    private void Awake()
    {
        _stats = FindAnyObjectByType<LevelStats>();

        if (_stats == null)
        {
            Debug.LogError("LevelStats not found in scene", this);
        }
    }

    private void OnEnable()
    {
        restartButton.onClick.AddListener(Restart);
        nextButton.onClick.AddListener(Next);
    }

    private void OnDisable()
    {
        restartButton.onClick.RemoveListener(Restart);
        nextButton.onClick.RemoveListener(Next);
    }

    private void Update()
    {
        if (EventSystem.current.currentSelectedGameObject == null)
        {
            SelectDefaultButton();
        }
    }

    public void Show(string nextScene)
    {
        _nextScene = nextScene;

        killsText.text = $"{Localization.Get("Kills")}: {_stats.Kills} / {_stats.TotalEnemies}";
        timeText.text = $"{Localization.Get("Time")}: {TimeSpan.FromSeconds(_stats.Elapsed):mm\\:ss}";
        nextButton.gameObject.SetActive(!string.IsNullOrEmpty(nextScene));

        gameObject.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SelectDefaultButton();
    }

    private void SelectDefaultButton()
    {
        Button button = nextButton.gameObject.activeSelf ? nextButton : restartButton;
        EventSystem.current.SetSelectedGameObject(button.gameObject);
    }

    private void Next()
    {
        Time.timeScale = 1f;
        playerHealth.SaveToSession();
        GameSession.CommitLevelStart();
        SceneManager.LoadScene(_nextScene);
    }

    private void Restart()
    {
        Time.timeScale = 1f;
        GameSession.RestartLevel();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}