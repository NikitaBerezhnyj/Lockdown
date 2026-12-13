using UnityEngine;

public class Breakable : MonoBehaviour, IDamageable
{
    [SerializeField] private float health = 50f;
    [SerializeField] private GameObject breakEffect;
    [SerializeField] private LootTable lootTable;
    [SerializeField] private AudioClip breakSound;

    public bool DropsLoot => lootTable != null;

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
        Sound.PlayAt(breakSound, transform.position);
        Instantiate(breakEffect, transform.position, Quaternion.identity);

        if (lootTable != null)
        {
            lootTable.TrySpawnLoot(transform.position);
        }

        Destroy(gameObject);
    }
}
