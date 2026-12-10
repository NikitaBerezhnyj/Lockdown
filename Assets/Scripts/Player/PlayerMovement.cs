using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float gravity = -9.8f;

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 3f;

    [Header("Knockback")]
    [SerializeField] private float knockbackDeceleration = 40f;

    private bool _isGrounded = false;
    private Vector3 _playerVelocity;
    private Vector3 _knockbackVelocity;
    private float _boostMultiplier = 1f;
    private float _boostTimer;

    private CharacterController _controller;

    public bool IsGrounded => _isGrounded;
    public bool IsSprinting { get; private set; }
    // How hard the player pushes the move input, 0..1.
    public float MoveAmount { get; private set; }

    public event Action<bool> SpeedBoostChanged;
    public event Action Jumped;

    private void Start()
    {
        _controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (_boostTimer > 0f)
        {
            _boostTimer -= Time.deltaTime;

            if (_boostTimer <= 0f)
            {
                _boostTimer = 0f;
                _boostMultiplier = 1f;
                SpeedBoostChanged?.Invoke(false);
            }
        }

        _isGrounded = _controller.isGrounded;
    }

    public void ProcessMove(Vector2 input, bool isSprinting)
    {
        float currentSpeed = (isSprinting ? sprintSpeed : speed) * _boostMultiplier;
        MoveAmount = Mathf.Clamp01(input.magnitude);
        IsSprinting = isSprinting && MoveAmount > 0.1f;

        Vector3 moveDirection = Vector3.zero;
        moveDirection.x = input.x;
        moveDirection.z = input.y;
        moveDirection = transform.TransformDirection(moveDirection) * currentSpeed;

        _playerVelocity.y += gravity * Time.deltaTime;

        if (_isGrounded && _playerVelocity.y < 0)
        {
            _playerVelocity.y = -2f;
        }

        Vector3 finalVelocity = moveDirection + _knockbackVelocity + Vector3.up * _playerVelocity.y;
        CollisionFlags collision = _controller.Move(finalVelocity * Time.deltaTime);

        if ((collision & CollisionFlags.Above) != 0 && _playerVelocity.y > 0f)
        {
            _playerVelocity.y = 0f;
        }

        _knockbackVelocity = Vector3.MoveTowards(_knockbackVelocity, Vector3.zero, knockbackDeceleration * Time.deltaTime);
    }

    public void Jump()
    {
        if (_isGrounded)
        {
            _playerVelocity.y = Mathf.Sqrt(jumpHeight * -2.0f * gravity);
            Jumped?.Invoke();
        }
    }

    public void ApplyKnockback(Vector3 velocity)
    {
        _knockbackVelocity = velocity;
    }

    public void ApplySpeedBoost(float multiplier, float duration)
    {
        _boostMultiplier = multiplier;
        _boostTimer = duration;

        SpeedBoostChanged?.Invoke(true);
    }
}