using UnityEngine;

public static class GameSettings
{
    private const string VolumeKey = "Volume";
    private const string SensitivityKey = "Sensitivity";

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

    [RuntimeInitializeOnLoadMethod]
    private static void ApplySavedVolume()
    {
        AudioListener.volume = Volume;
    }
}
