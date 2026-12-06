using UnityEngine;

public class MeleeAttack : EnemyAttack
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private AudioClip attackSound;

    protected override void Attack(PlayerHealth target)
    {
        Sound.PlayAt(attackSound, transform.position);
        target.TakeDamage(damage, transform.position);
    }
}