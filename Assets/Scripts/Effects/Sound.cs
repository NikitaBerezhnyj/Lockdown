using UnityEngine;

public static class Sound
{
    private const float FullVolumeDistance = 3f;
    private const float HearingDistance = 35f;
    private const float PitchVariation = 0.05f;

    // Equally loud everywhere: the player's own sounds and the UI.
    public static void Play(AudioClip clip)
    {
        if (clip != null)
        {
            Object.DontDestroyOnLoad(Spawn(clip).gameObject);
        }
    }

    // Comes from a point in the world and fades with distance.
    public static void PlayAt(AudioClip clip, Vector3 position, float hearingDistance = HearingDistance)
    {
        if (clip == null)
        {
            return;
        }

        AudioSource source = Spawn(clip);
        source.transform.position = position;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = FullVolumeDistance;
        source.maxDistance = hearingDistance;
        source.dopplerLevel = 0f;
    }

    private static AudioSource Spawn(AudioClip clip)
    {
        AudioSource source = new GameObject(clip.name).AddComponent<AudioSource>();
        source.clip = clip;
        source.pitch = Random.Range(1f - PitchVariation, 1f + PitchVariation);
        source.Play();

        Object.Destroy(source.gameObject, clip.length / source.pitch);
        return source;
    }
}
