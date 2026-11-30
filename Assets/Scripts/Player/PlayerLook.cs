using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private Camera camera;
    [SerializeField] private float xSensitivity = 30f;
    [SerializeField] private float ySensitivity = 30f;

    private float _xRotation = 0f;
    private float _defaultFieldOfView;

    private void Awake()
    {
        _defaultFieldOfView = camera.fieldOfView;
    }

    public void ProcessLook(Vector2 input)
    {
        float zoom = camera.fieldOfView / _defaultFieldOfView;
        float mouseX = input.x * zoom;
        float mouseY = input.y * zoom;
        _xRotation -= (mouseY * Time.deltaTime) * ySensitivity;
        _xRotation = Mathf.Clamp(_xRotation, -80f, 80f);
        camera.transform.localRotation = Quaternion.Euler(_xRotation, 0, 0);
        transform.Rotate(Vector3.up * (mouseX * Time.deltaTime) * xSensitivity);
    }
}