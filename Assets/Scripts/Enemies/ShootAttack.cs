using UnityEngine;

public class ShootAttack : EnemyAttack
{
    private const float MaxShotDistance = 100f;

    [Header("Shooting")]
    [SerializeField] private Transform muzzle;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private LayerMask shotMask;
    [SerializeField] private float shotDamage = 8f;
    [SerializeField] private int pellets = 1;
    [SerializeField, Range(0f, 0.5f)] private float spread = 0.05f;
    [SerializeField] private ShotEffects effects;

    [Header("Burst")]
    [SerializeField] private int shotsPerBurst;
    [SerializeField] private float burstPause = 2f;

    [Header("Melee")]
    [SerializeField] private float meleeRange = 2f;
    [SerializeField] private float meleeDamage = 10f;
    [SerializeField] private float meleeCooldown;

    [Header("Sounds")]
    [SerializeField] private AudioClip shotSound;
    [SerializeField] private AudioClip strikeSound;

    private Enemy _enemy;
    private int _shotsInBurst;
    private float _burstResumeTime;
    private float _nextMeleeTime;

    private void Awake()
    {
        _enemy = GetComponent<Enemy>();
    }

    public override bool CanAttack(PlayerHealth target)
    {
        if (IsInMeleeRange(target))
        {
            return true;
        }

        if (Time.time < _burstResumeTime)
        {
            return false;
        }

        if (Physics.CheckSphere(muzzle.position, 0.1f, obstacleMask))
        {
            return false;
        }

        return !Physics.Linecast(muzzle.position, _enemy.PlayerCenter, obstacleMask);
    }

    protected override void Attack(PlayerHealth target)
    {
        if (IsInMeleeRange(target))
        {
            Strike(target);
            return;
        }

        Shoot();
        CountBurstShot();
    }

    private bool IsInMeleeRange(PlayerHealth target)
    {
        return Vector3.Distance(transform.position, target.transform.position) <= meleeRange;
    }

    private void Strike(PlayerHealth target)
    {
        if (Time.time < _nextMeleeTime)
        {
            return;
        }

        _nextMeleeTime = Time.time + meleeCooldown;
        Sound.PlayAt(strikeSound, transform.position);
        target.TakeDamage(meleeDamage, transform.position);
    }

    private void CountBurstShot()
    {
        if (shotsPerBurst <= 0)
        {
            return;
        }

        _shotsInBurst++;

        if (_shotsInBurst >= shotsPerBurst)
        {
            _shotsInBurst = 0;
            _burstResumeTime = Time.time + burstPause;
        }
    }

    private void Shoot()
    {
        Vector3 aimDirection = (_enemy.PlayerCenter - muzzle.position).normalized;

        effects.PlayMuzzleFlash();
        Sound.PlayAt(shotSound, muzzle.position);

        for (int i = 0; i < pellets; i++)
        {
            Vector3 direction = (aimDirection + Random.insideUnitSphere * spread).normalized;

            if (Physics.Raycast(muzzle.position, direction, out RaycastHit hit, MaxShotDistance, shotMask))
            {
                ApplyHit(hit);
                effects.PlayTracer(hit.point);
            }
            else
            {
                effects.PlayTracer(muzzle.position + direction * MaxShotDistance);
            }
        }
    }

    private void ApplyHit(RaycastHit hit)
    {
        PlayerHealth player = hit.collider.GetComponentInParent<PlayerHealth>();

        if (player != null)
        {
            player.TakeDamage(shotDamage, transform.position);
            return;
        }

        effects.PlayImpact(hit);
    }
}