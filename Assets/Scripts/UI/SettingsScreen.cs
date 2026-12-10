using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SettingsScreen : MonoBehaviour
{
    [SerializeField] private Button resolutionButton;
    [SerializeField] private TMP_Text resolutionText;
    [SerializeField] private Button fullscreenButton;
    [SerializeField] private TMP_Text fullscreenText;
    [SerializeField] private Button frameRateButton;
    [SerializeField] private TMP_Text frameRateText;
    [SerializeField] private Button bloodButton;
    [SerializeField] private TMP_Text bloodText;
    [SerializeField] private Button invertYButton;
    [SerializeField] private TMP_Text invertYText;
    [SerializeField] private Button languageButton;
    [SerializeField] private TMP_Text languageText;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private Button controlsButton;
    [SerializeField] private ControlsScreen controlsScreen;
    [SerializeField] private GameObject content;
    [SerializeField] private Button backButton;

    private List<Vector2Int> _resolutions;
    private Vector2Int _resolution;
    private bool _isFullscreen;
    private GameObject _previousSelection;

    public bool IsOpen => gameObject.activeSelf;

    private void Awake()
    {
        _resolutions = Screen.resolutions
            .Select(resolution => new Vector2Int(resolution.width, resolution.height))
            .Distinct()
            .ToList();
    }

    private void OnEnable()
    {
        _resolution = new Vector2Int(Screen.width, Screen.height);
        _isFullscreen = Screen.fullScreen;
        volumeSlider.value = GameSettings.Volume;
        sensitivitySlider.value = GameSettings.Sensitivity;
        UpdateLabels();

        resolutionButton.onClick.AddListener(SelectNextResolution);
        fullscreenButton.onClick.AddListener(ToggleFullscreen);
        frameRateButton.onClick.AddListener(SelectNextFrameRate);
        bloodButton.onClick.AddListener(ToggleBlood);
        invertYButton.onClick.AddListener(ToggleInvertY);
        languageButton.onClick.AddListener(SelectNextLanguage);
        Localization.Changed += UpdateLabels;
        volumeSlider.onValueChanged.AddListener(SetVolume);
        sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
        controlsButton.onClick.AddListener(OpenControls);
        controlsScreen.Closed += OnControlsClosed;
        backButton.onClick.AddListener(Hide);
    }

    private void OnDisable()
    {
        resolutionButton.onClick.RemoveListener(SelectNextResolution);
        fullscreenButton.onClick.RemoveListener(ToggleFullscreen);
        frameRateButton.onClick.RemoveListener(SelectNextFrameRate);
        bloodButton.onClick.RemoveListener(ToggleBlood);
        invertYButton.onClick.RemoveListener(ToggleInvertY);
        languageButton.onClick.RemoveListener(SelectNextLanguage);
        Localization.Changed -= UpdateLabels;
        volumeSlider.onValueChanged.RemoveListener(SetVolume);
        sensitivitySlider.onValueChanged.RemoveListener(SetSensitivity);
        controlsButton.onClick.RemoveListener(OpenControls);
        controlsScreen.Closed -= OnControlsClosed;
        backButton.onClick.RemoveListener(Hide);

        PlayerPrefs.Save();
    }

    private void Update()
    {
        if (controlsScreen.IsOpen)
        {
            return;
        }

        if (EventSystem.current.currentSelectedGameObject == null)
        {
            SelectFirstControl();
        }
    }

    public void Show()
    {
        _previousSelection = EventSystem.current.currentSelectedGameObject;
        gameObject.SetActive(true);
        SelectFirstControl();
    }

    public void Hide()
    {
        if (controlsScreen.IsOpen)
        {
            controlsScreen.Hide();
        }

        gameObject.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_previousSelection);
    }

    // Esc or B: closes the controls screen first, then the settings.
    public void GoBack()
    {
        if (controlsScreen.IsOpen)
        {
            controlsScreen.GoBack();
        }
        else
        {
            Hide();
        }
    }

    private void OpenControls()
    {
        content.SetActive(false);
        controlsScreen.Show();
    }

    private void OnControlsClosed()
    {
        content.SetActive(true);
        EventSystem.current.SetSelectedGameObject(controlsButton.gameObject);
    }

    private void SelectFirstControl()
    {
        EventSystem.current.SetSelectedGameObject(resolutionButton.gameObject);
    }

    private void SelectNextResolution()
    {
        if (_resolutions.Count == 0)
        {
            return;
        }

        int next = (_resolutions.IndexOf(_resolution) + 1) % _resolutions.Count;
        _resolution = _resolutions[next];
        ApplyScreen();
    }

    private void ToggleFullscreen()
    {
        _isFullscreen = !_isFullscreen;
        ApplyScreen();
    }

    private void SelectNextFrameRate()
    {
        int[] rates = GameSettings.FrameRates;
        int next = (Array.IndexOf(rates, GameSettings.FrameRate) + 1) % rates.Length;
        GameSettings.FrameRate = rates[next];
        UpdateLabels();
    }

    private void ToggleBlood()
    {
        GameSettings.Blood = !GameSettings.Blood;
        UpdateLabels();
    }

    private void ToggleInvertY()
    {
        GameSettings.InvertY = !GameSettings.InvertY;
        UpdateLabels();
    }

    private void SelectNextLanguage()
    {
        int languageCount = Enum.GetValues(typeof(Language)).Length;
        Localization.Current = (Language)(((int)Localization.Current + 1) % languageCount);
    }

    private void ApplyScreen()
    {
        FullScreenMode mode = _isFullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        Screen.SetResolution(_resolution.x, _resolution.y, mode);
        UpdateLabels();
    }

    private void UpdateLabels()
    {
        resolutionText.text = $"{Localization.Get("RESOLUTION")}: {_resolution.x} x {_resolution.y}";
        fullscreenText.text = $"{Localization.Get("FULLSCREEN")}: {Localization.Get(_isFullscreen ? "ON" : "OFF")}";
        frameRateText.text = $"{Localization.Get("FPS LIMIT")}: {GameSettings.FrameRate}";
        bloodText.text = $"{Localization.Get("BLOOD")}: {Localization.Get(GameSettings.Blood ? "ON" : "OFF")}";
        invertYText.text = $"{Localization.Get("INVERT Y")}: {Localization.Get(GameSettings.InvertY ? "ON" : "OFF")}";
        languageText.text = $"{Localization.Get("LANGUAGE")}: {Localization.GetName(Localization.Current)}";
    }

    private void SetVolume(float value)
    {
        GameSettings.Volume = value;
    }

    private void SetSensitivity(float value)
    {
        GameSettings.Sensitivity = value;
    }
}
