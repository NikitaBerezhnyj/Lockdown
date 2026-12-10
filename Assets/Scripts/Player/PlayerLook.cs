using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private Camera camera;
    [SerializeField] private Vector2 mouseSensitivity = new Vector2(0.15f, 0.15f);
    [SerializeField] private Vector2 stickSensitivity = new Vector2(150f, 30f);

    private float _xRotation = 0f;
    private float _defaultFieldOfView;

    private void Awake()
    {
        _defaultFieldOfView = camera.fieldOfView;
    }

    public void ProcessLook(Vector2 input, bool isPointer)
    {
        float zoom = camera.fieldOfView / _defaultFieldOfView;
        Vector2 sensitivity = isPointer ? mouseSensitivity : stickSensitivity * Time.deltaTime;
        Vector2 rotation = Vector2.Scale(input, sensitivity) * (GameSettings.Sensitivity * zoom);

        if (GameSettings.InvertY)
        {
            rotation.y = -rotation.y;
        }

        _xRotation = Mathf.Clamp(_xRotation - rotation.y, -80f, 80f);
        camera.transform.localRotation = Quaternion.Euler(_xRotation, 0, 0) * CameraShake.Offset;
        transform.Rotate(Vector3.up * rotation.x);
    }
}