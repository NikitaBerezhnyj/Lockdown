using UnityEngine;

public class FloatingItem : MonoBehaviour
{
    [Header("Floating")]
    [SerializeField] private float amplitude = 0.25f;
    [SerializeField] private float cyclesPerSecond = 0.5f;

    [Header("Rotation")]
    [SerializeField] private Vector3 rotationAxis = Vector3.right;
    [SerializeField] private float degreesPerSecond = 90f;

    private Vector3 _startPosition;

    private void Start()
    {
        _startPosition = transform.localPosition;
    }

    private void Update()
    {
        float offset = Mathf.Sin(Time.time * cyclesPerSecond * 2f * Mathf.PI) * amplitude;
        transform.localPosition = _startPosition + Vector3.up * offset;

        transform.Rotate(rotationAxis, degreesPerSecond * Time.deltaTime, Space.Self);
    }
}