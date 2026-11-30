using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BossMeleeAttack : EnemyAttack
{
    [Header("Swing")]
    [SerializeField] private float damage = 25f;
    [SerializeField] private float hitRange = 3.2f;
    [SerializeField] private float windupTime = 0.45f;
    [SerializeField] private float recoveryTime = 0.5f;
    [SerializeField] private float knockbackSpeed = 12f;

    private Boss _boss;
    private NavMeshAgent _agent;

    public bool IsSwinging { get; private set; }

    private void Awake()
    {
        _boss = GetComponent<Boss>();
        _agent = GetComponent<NavMeshAgent>();
    }

    protected override void Attack(PlayerHealth target)
    {
        StartCoroutine(Swing(target));
    }

    private IEnumerator Swing(PlayerHealth target)
    {
        IsSwinging = true;
        _agent.velocity = Vector3.zero;
        _boss.ShowWindup(true);

        yield return new WaitForSeconds(windupTime);

        _boss.ShowWindup(false);
        TryHit(target);

        yield return new WaitForSeconds(recoveryTime);

        IsSwinging = false;
    }

    private void TryHit(PlayerHealth target)
    {
        Vector3 offset = target.transform.position - transform.position;
        offset.y = 0f;

        if (offset.magnitude > hitRange)
        {
            return;
        }

        target.TakeDamage(damage);
        target.GetComponent<PlayerMovement>().ApplyKnockback(offset.normalized * knockbackSpeed);
    }
}