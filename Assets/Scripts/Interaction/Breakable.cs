using UnityEngine;

public class Breakable : MonoBehaviour, IDamageable
{
    [SerializeField] private float health = 50f;
    [SerializeField] private GameObject breakEffect;
    [SerializeField] private LootTable lootTable;

    public void TakeDamage(float damageAmount)
    {
        if (health <= 0f)
        {
            return;
        }

        health -= damageAmount;

        if (health <= 0f)
        {
            Break();
        }
    }

    private void Break()
    {
        Instantiate(breakEffect, transform.position, Quaternion.identity);

        if (lootTable != null)
        {
            lootTable.TrySpawnLoot(transform.position);
        }

        Destroy(gameObject);
    }
}
