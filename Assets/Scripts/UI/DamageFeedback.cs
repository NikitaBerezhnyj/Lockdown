using UnityEngine;
using UnityEngine.UI;

public class DamageFeedback : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private RawImage vignette;
    [SerializeField] private RawImage directionMarker;
    [SerializeField] private float vignetteTime = 0.6f;
    [SerializeField] private float markerTime = 1.2f;

    [Header("Low Health")]
    [SerializeField] private float lowHealth = 50f;
    [SerializeField] private float minPulseSpeed = 3f;
    [SerializeField] private float maxPulseSpeed = 14f;
    [SerializeField, Range(0f, 1f)] private float maxPulseAlpha = 0.9f;

    private Vector3 _sourcePosition;
    private float _timeSinceHit = float.MaxValue;
    private float _pulsePhase;

    private void OnEnable()
    {
        playerHealth.Damaged += OnDamaged;
    }

    private void OnDisable()
    {
        playerHealth.Damaged -= OnDamaged;
    }

    private void Update()
    {
        _timeSinceHit += Time.deltaTime;

        SetAlpha(vignette, Mathf.Max(1f - _timeSinceHit / vignetteTime, GetLowHealthAlpha()));
        // The marker stays fully visible for the first half of its time.
        SetAlpha(directionMarker, 2f - 2f * _timeSinceHit / markerTime);
        PointMarkerAtSource();
    }

    private void OnDamaged(Vector3 sourcePosition)
    {
        _sourcePosition = sourcePosition;
        _timeSinceHit = 0f;
    }

    // The less health is left, the brighter and faster the pulse.
    private float GetLowHealthAlpha()
    {
        if (playerHealth.Health > lowHealth)
        {
            return 0f;
        }

        float danger = 1f - playerHealth.Health / lowHealth;
        _pulsePhase += Mathf.Lerp(minPulseSpeed, maxPulseSpeed, danger) * Time.deltaTime;
        float pulse = (Mathf.Sin(_pulsePhase) + 1f) * 0.5f;

        return Mathf.Lerp(0.3f, 1f, danger) * Mathf.Lerp(0.3f, 1f, pulse) * maxPulseAlpha;
    }

    // Updated every frame, so the marker stays on the attacker while the player turns.
    private void PointMarkerAtSource()
    {
        Transform player = playerHealth.transform;
        Vector3 toSource = Vector3.ProjectOnPlane(_sourcePosition - player.position, Vector3.up);
        float angle = Vector3.SignedAngle(player.forward, toSource, Vector3.up);

        directionMarker.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -angle);
    }

    private static void SetAlpha(Graphic graphic, float alpha)
    {
        Color color = graphic.color;
        color.a = Mathf.Clamp01(alpha);
        graphic.color = color;
    }
}
