using System.Collections.Generic;
using UnityEngine;

// Blood stains on the floor where enemies die. Only the newest ones stay, so the floor never fills up.
// Stains are left even with blood turned off, just hidden, so turning it back on shows them.
public static class BloodDecals
{
    private const int MaxDecals = 30;
    private const float RayHeight = 1f;
    private const float RayLength = 4f;
    private const float FloorOffset = 0.01f;
    private const float LayerStep = 0.001f;

    private static readonly Queue<GameObject> Decals = new Queue<GameObject>();
    private static Material _material;
    private static int _spawnCount;

    public static void Spawn(Vector3 position, float size)
    {
        if (size <= 0f || !TryFindFloor(position, out RaycastHit floor))
        {
            return;
        }

        // Stains left in an earlier scene are already destroyed.
        while (Decals.Count > 0 && Decals.Peek() == null)
        {
            Decals.Dequeue();
        }

        if (Decals.Count >= MaxDecals)
        {
            Object.Destroy(Decals.Dequeue());
        }

        if (_material == null)
        {
            _material = Resources.Load<Material>("BloodDecal");
        }

        GameObject decal = GameObject.CreatePrimitive(PrimitiveType.Quad);
        decal.name = "Blood";
        Object.Destroy(decal.GetComponent<Collider>());

        MeshRenderer renderer = decal.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = _material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        // Each new stain sits a hair higher, so overlapping stains don't flicker.
        float height = FloorOffset + _spawnCount++ % 10 * LayerStep;
        Quaternion faceUp = Quaternion.LookRotation(-floor.normal);
        Quaternion spin = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

        decal.transform.SetPositionAndRotation(floor.point + floor.normal * height, faceUp * spin);
        decal.transform.localScale = Vector3.one * (size * Random.Range(0.8f, 1.2f));

        decal.SetActive(GameSettings.Blood);
        Decals.Enqueue(decal);
    }

    public static void SetVisible(bool isVisible)
    {
        foreach (GameObject decal in Decals)
        {
            if (decal != null)
            {
                decal.SetActive(isVisible);
            }
        }
    }

    // The first surface below that can't break: not the dead enemy itself, a crate or a barrel.
    private static bool TryFindFloor(Vector3 position, out RaycastHit floor)
    {
        RaycastHit[] hits = Physics.RaycastAll(position + Vector3.up * RayHeight, Vector3.down, RayLength, ~0, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.GetComponentInParent<IDamageable>() == null)
            {
                floor = hit;
                return true;
            }
        }

        floor = default;
        return false;
    }
}
