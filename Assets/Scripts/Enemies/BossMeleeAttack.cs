using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BossMeleeAttack : EnemyAttack
{
    [Header("Dash")]
    [SerializeField] private float windupTime = 0.35f;
    [SerializeField] private float dashSpeed = 18f;
    [SerializeField] private float dashDuration = 0.4f;

    [Header("Hit")]
    [SerializeField] private float damage = 25f;
    [SerializeField] private float hitRange = 1.8f;
    [SerializeField] private float knockbackSpeed = 16f;

    [Header("Recovery")]
    [SerializeField] private float hitRecoveryTime = 0.9f;
    [SerializeField] private float missRecoveryTime = 0.2f;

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
        return !_agent.Raycast(target.transform.position, out _);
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

        for (float time = 0f; time < windupTime; time += Time.deltaTime)
        {
            transform.rotation = Quaternion.LookRotation(GetFlatOffset(target));
            yield return null;
        }

        _boss.ShowWindup(false);

        // The direction is locked here, so the player can dodge sideways.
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

        target.TakeDamage(damage, transform.position);
        target.GetComponent<PlayerMovement>().ApplyKnockback(offset.normalized * knockbackSpeed);
        return true;
    }

    private Vector3 GetFlatOffset(PlayerHealth target)
    {
        Vector3 offset = target.transform.position - transform.position;
        offset.y = 0f;
        return offset;
    }
}