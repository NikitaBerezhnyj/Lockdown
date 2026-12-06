using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(PlayerMovement), typeof(PlayerHealth))]
public class PlayerSounds : MonoBehaviour
{
    [SerializeField] private AudioClip[] footsteps;
    [SerializeField] private float stepDistance = 2.2f;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private AudioClip deathSound;

    private const float HurtSoundInterval = 0.4f;

    private CharacterController _controller;
    private PlayerMovement _movement;
    private PlayerHealth _health;
    private float _distance;
    private float _nextHurtSoundTime;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _movement = GetComponent<PlayerMovement>();
        _health = GetComponent<PlayerHealth>();
    }

    private void OnEnable()
    {
        _movement.Jumped += PlayJump;
        _health.Damaged += PlayHurt;
        _health.Died += PlayDeath;
    }

    private void OnDisable()
    {
        _movement.Jumped -= PlayJump;
        _health.Damaged -= PlayHurt;
        _health.Died -= PlayDeath;
    }

    private void Update()
    {
        if (!_controller.isGrounded)
        {
            return;
        }

        Vector3 velocity = _controller.velocity;
        velocity.y = 0f;
        _distance += velocity.magnitude * Time.deltaTime;

        if (_distance >= stepDistance)
        {
            _distance = 0f;
            Sound.Play(footsteps[Random.Range(0, footsteps.Length)]);
        }
    }

    private void PlayJump()
    {
        Sound.Play(jumpSound);
    }

    private void PlayHurt(Vector3 sourcePosition)
    {
        // Several pellets can hit at once.
        if (_health.Health <= 0f || Time.time < _nextHurtSoundTime)
        {
            return;
        }

        _nextHurtSoundTime = Time.time + HurtSoundInterval;
        Sound.Play(hurtSound);
    }

    private void PlayDeath()
    {
        Sound.Play(deathSound);
    }
}
