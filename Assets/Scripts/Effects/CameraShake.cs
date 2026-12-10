using UnityEngine;

// A short shake of the player's camera from shots, explosions and the boss's hit; it fades out on its own.
public static class CameraShake
{
    private const float MaxAngle = 3f;
    private const float FadePerSecond = 2f;
    private const float Frequency = 25f;

    private static float _strength;
    private static float _addedTime;

    private static float Strength => Mathf.Max(_strength - (Time.time - _addedTime) * FadePerSecond, 0f);

    // Applied by PlayerLook on top of the camera's rotation.
    public static Quaternion Offset
    {
        get
        {
            float angle = Strength * MaxAngle;

            if (angle <= 0f)
            {
                return Quaternion.identity;
            }

            float time = Time.time * Frequency;
            float pitch = (Mathf.PerlinNoise(time, 0f) - 0.5f) * 2f * angle;
            float yaw = (Mathf.PerlinNoise(0f, time) - 0.5f) * 2f * angle;

            return Quaternion.Euler(pitch, yaw, 0f);
        }
    }

    // strength: 0..1, where 1 is the strongest shake.
    public static void Add(float strength)
    {
        _strength = Mathf.Clamp01(Strength + strength);
        _addedTime = Time.time;
    }

    // Weaker the further the camera is from the source; none beyond the radius.
    public static void AddAt(Vector3 source, float strength, float radius)
    {
        Camera camera = Camera.main;

        if (camera != null)
        {
            float distance = Vector3.Distance(camera.transform.position, source);
            Add(strength * Mathf.Clamp01(1f - distance / radius));
        }
    }
}
