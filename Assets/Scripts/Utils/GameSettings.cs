using UnityEngine;

public static class GameSettings
{
    private const string VolumeKey = "Volume";
    private const string SensitivityKey = "Sensitivity";
    private const string FrameRateKey = "FrameRate";
    private const int DefaultFrameRate = 60;

    public static readonly int[] FrameRates = { 30, 60, 90, 120, 144 };

    public static float Volume
    {
        get => PlayerPrefs.GetFloat(VolumeKey, 1f);
        set
        {
            PlayerPrefs.SetFloat(VolumeKey, value);
            AudioListener.volume = value;
        }
    }

    public static float Sensitivity
    {
        get => PlayerPrefs.GetFloat(SensitivityKey, 1f);
        set => PlayerPrefs.SetFloat(SensitivityKey, value);
    }

    public static int FrameRate
    {
        get => PlayerPrefs.GetInt(FrameRateKey, DefaultFrameRate);
        set
        {
            PlayerPrefs.SetInt(FrameRateKey, value);
            Application.targetFrameRate = value;
        }
    }

    [RuntimeInitializeOnLoadMethod]
    private static void ApplySavedSettings()
    {
        AudioListener.volume = Volume;
        Application.targetFrameRate = FrameRate;
    }
}
