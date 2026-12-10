using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BossMeleeAttack : EnemyAttack
{
    [Header("Dash")]
    [SerializeField] private float windupTime = 0.65f;
    [Tooltip("How long before the dash the boss stops turning after the player")]
    [SerializeField] private float aimLockTime = 0.15f;
    [Tooltip("How far ahead of a moving player the dash aims: 0 at the player, 1 where they will be")]
    [SerializeField, Range(0f, 1f)] private float aimLead = 0.5f;
    [SerializeField] private float dashSpeed = 18f;
    [SerializeField] private float dashDuration = 0.4f;

    [Header("Hit")]
    [SerializeField] private float damage = 25f;
    [SerializeField] private float hitRange = 1.8f;
    [SerializeField] private float knockbackSpeed = 16f;

    [Header("Recovery")]
    [SerializeField] private float hitRecoveryTime = 0.9f;
    [SerializeField] private float missRecoveryTime = 0.2f;

    [Header("Sounds")]
    [SerializeField] private AudioClip dashSound;
    [SerializeField] private AudioClip hitSound;

    private const float NavMeshSearchDistance = 3f;
    private const float HitShake = 0.6f;

    private Boss _boss;
    private NavMeshAgent _agent;

    public bool IsDashing { get; private set; }

    private void Awake()
    {
        _boss = GetComponent<Boss>();
        _agent = GetComponent<NavMeshAgent>();
    }

    public override bool CanAttack(PlayerHealth target)
    {
        // The player can stand off the NavMesh: close to a wall or on a crate.
        return NavMesh.SamplePosition(target.transform.position, out NavMeshHit ground, NavMeshSearchDistance, NavMesh.AllAreas)
            && !_agent.Raycast(ground.position, out _);
    }

    protected override void Attack(PlayerHealth target)
    {
        StartCoroutine(Dash(target));
    }

    private IEnumerator Dash(PlayerHealth target)
    {
        IsDashing = true;
        _agent.velocity = Vector3.zero;
        _boss.ShowWindup(true);

        Vector3 lastTargetPosition = target.transform.position;
        Vector3 targetVelocity = Vector3.zero;

        for (float time = 0f; time < windupTime; time += Time.deltaTime)
        {
            if (Time.deltaTime > 0f)
            {
                Vector3 frameVelocity = (target.transform.position - lastTargetPosition) / Time.deltaTime;
                targetVelocity = Vector3.Lerp(targetVelocity, frameVelocity, 10f * Time.deltaTime);
                lastTargetPosition = target.transform.position;
            }

            if (time < windupTime - aimLockTime)
            {
                transform.rotation = Quaternion.LookRotation(GetAimOffset(target, targetVelocity));
            }

            yield return null;
        }

        _boss.ShowWindup(false);
        Sound.PlayAt(dashSound, transform.position);

        // The direction is already locked, so the player can dodge sideways.
        Vector3 direction = transform.forward;
        bool hasHit = false;

        for (float time = 0f; time < dashDuration && !hasHit; time += Time.deltaTime)
        {
            _agent.Move(direction * (dashSpeed * Time.deltaTime));
            hasHit = TryHit(target);
            yield return null;
        }

        yield return new WaitForSeconds(hasHit ? hitRecoveryTime : missRecoveryTime);

        IsDashing = false;
    }

    private bool TryHit(PlayerHealth target)
    {
        Vector3 offset = GetFlatOffset(target);

        if (offset.magnitude > hitRange)
        {
            return false;
        }

        Sound.PlayAt(hitSound, transform.position);
        target.TakeDamage(damage, transform.position);
        CameraShake.Add(HitShake);
        target.GetComponent<PlayerMovement>().ApplyKnockback(offset.normalized * knockbackSpeed);
        return true;
    }

    // Toward where a moving player will be when the dash reaches them, so running in circles doesn't dodge it.
    private Vector3 GetAimOffset(PlayerHealth target, Vector3 targetVelocity)
    {
        Vector3 offset = GetFlatOffset(target);
        float timeToReach = aimLockTime + offset.magnitude / dashSpeed;
        Vector3 lead = targetVelocity * (timeToReach * aimLead);
        lead.y = 0f;

        Vector3 aim = offset + lead;
        return aim.sqrMagnitude > 0.01f ? aim : offset;
    }

    private Vector3 GetFlatOffset(PlayerHealth target)
    {
        Vector3 offset = target.transform.position - transform.position;
        offset.y = 0f;
        return offset;
    }
}