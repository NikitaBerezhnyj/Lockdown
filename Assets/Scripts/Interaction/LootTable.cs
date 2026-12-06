using UnityEngine;

[System.Serializable]
public struct LootEntry
{
    public GameObject pickupPrefab;
    [Min(0f)] public float weight;
}

[CreateAssetMenu(menuName = "Game/Loot Table", fileName = "LootTable")]
public class LootTable : ScriptableObject
{
    private const float HoverHeight = 0.7f;
    private const float MaxGroundDistance = 10f;

    [SerializeField] private LootEntry[] entries;
    [SerializeField, Min(0f)] private float nothingWeight = 60f;

    public void TrySpawnLoot(Vector3 position)
    {
        float total = nothingWeight;

        foreach (LootEntry entry in entries)
        {
            total += entry.weight;
        }

        float roll = Random.Range(0f, total);

        if (roll < nothingWeight)
        {
            return;
        }

        roll -= nothingWeight;

        foreach (LootEntry entry in entries)
        {
            if (roll < entry.weight)
            {
                Instantiate(entry.pickupPrefab, GetPositionAboveGround(position), Quaternion.identity);
                return;
            }

            roll -= entry.weight;
        }
    }

    // Owners have their pivots at different heights, so loot is always placed relative to the ground.
    private static Vector3 GetPositionAboveGround(Vector3 position)
    {
        Vector3 origin = position + Vector3.up * 0.5f;
        int groundMask = LayerMask.GetMask("Environment");

        return Physics.Raycast(origin, Vector3.down, out RaycastHit hit, MaxGroundDistance, groundMask)
            ? hit.point + Vector3.up * HoverHeight
            : position;
    }
}
