using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour, IDamageable
{
    [Header("Stats")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float speed = 3f;

    [Header("Vision")]
    [SerializeField] private float viewDistance = 15f;
    [SerializeField, Range(10f, 360f)] private float viewAngle = 120f;
    [SerializeField] private float eyeHeight = 1f;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private float reactionTime = 0.3f;

    [Header("Loot")]
    [SerializeField] private LootTable lootTable;

    [Header("Blood")]
    [Tooltip("Size of the blood stain left on death; 0 leaves none")]
    [SerializeField] private float bloodSize = 1.5f;

    [Header("Sounds")]
    [SerializeField] private AudioClip alertSound;
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private AudioClip deathSound;

    private const float HurtSoundInterval = 0.4f;
    private const float SightRadius = 0.15f;
    private const float AimAngle = 25f;
    private const float HitFlashDuration = 0.06f;

    // A dim blood-red glow, not a bright arcade flash: the game is meant to feel grim.
    private static readonly Color HitFlashColor = new Color(0.35f, 0.03f, 0.02f);

    private static readonly int EmissionMapId = Shader.PropertyToID("_EmissionMap");
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    private float _health;
    private PlayerHealth _player;
    private Collider _playerCollider;
    private NavMeshAgent _agent;
    private bool _isAlerted;
    private Vector3 _lastKnownPosition;
    private float _nextHurtSoundTime;
    private float _attackAllowedTime;
    private MeshRenderer[] _renderers;
    private MaterialPropertyBlock _hitFlash;
    private Coroutine _hitFlashRoutine;

    public float Health => _health;
    public float MaxHealth => maxHealth;
    public float Speed => speed;
    public bool SeesPlayer { get; private set; }
    public bool Bleeds => bloodSize > 0f;
    public Vector3 PlayerCenter => _playerCollider.bounds.center;
    public static event Action Killed;

    protected EnemyAttack CurrentAttack { get; set; }

    private bool CanMove => _agent != null;

    protected virtual void Awake()
    {
        _health = maxHealth;
        _player = FindAnyObjectByType<PlayerHealth>();
        _playerCollider = _player.GetComponent<Collider>();
        CurrentAttack = GetComponent<EnemyAttack>();
        _agent = GetComponent<NavMeshAgent>();

        // The glow covers the whole model, on top of whatever material it has.
        _renderers = GetComponentsInChildren<MeshRenderer>();
        _hitFlash = new MaterialPropertyBlock();
        _hitFlash.SetTexture(EmissionMapId, Texture2D.whiteTexture);
        _hitFlash.SetColor(EmissionColorId, HitFlashColor);

        if (CanMove)
        {
            _agent.speed = speed;
            _agent.stoppingDistance = 0.5f;
        }
    }

    protected virtual void Update()
    {
        if (_player == null || _player.Health <= 0)
        {
            StopMoving();
            return;
        }

        SeesPlayer = CanSeePlayer();

        if (SeesPlayer)
        {
            if (!_isAlerted)
            {
                Sound.PlayAt(alertSound, transform.position);
            }

            Alert();
        }

        if (!_isAlerted)
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, _player.transform.position);

        if (SeesPlayer && distance <= CurrentAttack.Range && CurrentAttack.CanAttack(_player))
        {
            StopMoving();
            FacePlayer();

            if (Time.time >= _attackAllowedTime && IsFacingPlayer())
            {
                CurrentAttack.TryAttack(_player);
            }
        }
        else if (CanMove)
        {
            _agent.SetDestination(_lastKnownPosition);

            if (!SeesPlayer && !_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance)
            {
                _isAlerted = false;
            }
        }
    }

    protected void Alert()
    {
        if (!_isAlerted)
        {
            _isAlerted = true;
            _attackAllowedTime = Time.time + reactionTime;
        }

        _lastKnownPosition = _player.transform.position;
    }

    private bool CanSeePlayer()
    {
        Vector3 eyes = transform.position + Vector3.up * eyeHeight;
        Vector3 direction = PlayerCenter - eyes;
        float distance = direction.magnitude;

        if (distance > viewDistance)
        {
            return false;
        }

        if (!_isAlerted && Vector3.Angle(transform.forward, direction) > viewAngle * 0.5f)
        {
            return false;
        }

        // Thicker than a ray, so a player who can barely see the enemy is not seen either.
        return !Physics.SphereCast(eyes, SightRadius, direction.normalized, out _, distance, obstacleMask);
    }

    protected void StopMoving()
    {
        if (CanMove)
        {
            _agent.ResetPath();
        }
    }

    protected void SetSpeed(float value)
    {
        if (CanMove)
        {
            _agent.speed = value;
        }
    }

    private void FacePlayer()
    {
        if (!CanMove)
        {
            return;
        }

        Vector3 flat = _player.transform.position - transform.position;
        flat.y = 0f;

        if (flat.sqrMagnitude < 0.01f)
        {
            return;
        }

        Quaternion target = Quaternion.LookRotation(flat);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, 10f * Time.deltaTime);
    }

    private bool IsFacingPlayer()
    {
        if (!CanMove)
        {
            return true;
        }

        Vector3 flat = _player.transform.position - transform.position;
        flat.y = 0f;

        return Vector3.Angle(transform.forward, flat) <= AimAngle;
    }

    public virtual void TakeDamage(float damageAmount)
    {
        if (_health <= 0)
        {
            return;
        }

        _health = Mathf.Max(_health - damageAmount, 0f);
        FlashOnHit();

        Alert();

        if (_health <= 0)
        {
            Die();
        }
        else
        {
            PlayHurtSound();
        }
    }

    private void FlashOnHit()
    {
        if (_hitFlashRoutine != null)
        {
            StopCoroutine(_hitFlashRoutine);
        }

        _hitFlashRoutine = StartCoroutine(HitFlash());
    }

    private IEnumerator HitFlash()
    {
        SetHitFlash(_hitFlash);
        yield return new WaitForSeconds(HitFlashDuration);
        SetHitFlash(null);
        _hitFlashRoutine = null;
    }

    private void SetHitFlash(MaterialPropertyBlock block)
    {
        foreach (MeshRenderer meshRenderer in _renderers)
        {
            meshRenderer.SetPropertyBlock(block);
        }
    }

    private void PlayHurtSound()
    {
        if (Time.time < _nextHurtSoundTime)
        {
            return;
        }

        _nextHurtSoundTime = Time.time + HurtSoundInterval;
        Sound.PlayAt(hurtSound, transform.position);
    }

    protected virtual void Die()
    {
        Sound.PlayAt(deathSound, transform.position);
        BloodDecals.Spawn(transform.position, bloodSize);

        if (lootTable != null)
        {
            lootTable.TrySpawnLoot(transform.position);
        }

        Killed?.Invoke();
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, viewDistance);
    }
}