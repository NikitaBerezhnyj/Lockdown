using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

    [SerializeField] private float speed = 6f;
    [SerializeField, Range(0f, 1f)] private float minLevel = 0.15f;
    [SerializeField] private bool isSmooth;
    [SerializeField] private AudioClip crackleSound;

    private const float CrackleDistance = 8f;

    private Light _light;
    private Material _bulb;
    private float _intensity;
    private Color _emission;
    private float _seed;
    private bool _isLit = true;

    private void Awake()
    {
        _light = GetComponentInChildren<Light>();
        _bulb = GetComponentInChildren<Renderer>().material;
        _intensity = _light.intensity;
        _emission = _bulb.GetColor(EmissionColor);
        _seed = transform.position.x + transform.position.z;
    }

    private void Update()
    {
        float level = Mathf.Lerp(minLevel, 1f, isSmooth ? GetPulse() : GetFlicker());

        _light.intensity = _intensity * level;
        _bulb.SetColor(EmissionColor, _emission * level);
    }

    private float GetPulse()
    {
        return (Mathf.Sin(Time.time * speed) + 1f) * 0.5f;
    }

    private float GetFlicker()
    {
        bool wasLit = _isLit;
        _isLit = Mathf.PerlinNoise(Time.time * speed, _seed) > 0.35f;

        if (_isLit && !wasLit)
        {
            Sound.PlayAt(crackleSound, transform.position, CrackleDistance);
        }

        return _isLit ? 1f : 0f;
    }
}
