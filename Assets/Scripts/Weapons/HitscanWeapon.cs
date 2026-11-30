using UnityEngine;

public class HitscanWeapon : Weapon
{
    [Header("Hitscan Settings")]
    [SerializeField] private float range = 100f;
    [SerializeField] private int pellets = 1;
    [SerializeField] private float spread = 0f;

    [Header("Effects")]
    [SerializeField] private ShotEffects effects;

    protected override void Fire()
    {
        effects.PlayMuzzleFlash();

        Vector3 origin = PlayerCamera.transform.position;

        for (int i = 0; i < pellets; i++)
        {
            Vector3 direction = GetSpreadDirection(spread);

            if (Physics.Raycast(origin, direction, out RaycastHit hit, range,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                ApplyHit(hit);
                effects.PlayImpact(hit);
                effects.PlayTracer(hit.point);
            }
            else
            {
                effects.PlayTracer(origin + direction * range);
            }
        }
    }
}