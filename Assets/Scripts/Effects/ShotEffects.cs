using UnityEngine;

public class ShotEffects : MonoBehaviour
{
    [SerializeField] private Tracer tracerPrefab;
    [SerializeField] private GameObject muzzleFlashPrefab;
    [SerializeField] private ParticleSystem impactPrefab;
    [Tooltip("Played instead of the impact on enemies that bleed, if blood is on")]
    [SerializeField] private ParticleSystem bloodImpactPrefab;
    [SerializeField] private float flashDuration = 0.05f;

    public void PlayMuzzleFlash()
    {
        Quaternion roll = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        GameObject flash = Instantiate(muzzleFlashPrefab, transform.position, transform.rotation * roll);

        flash.transform.SetParent(transform);

        foreach (Renderer part in flash.GetComponentsInChildren<Renderer>())
        {
            part.gameObject.layer = gameObject.layer;
        }

        Destroy(flash, flashDuration);
    }

    public void PlayTracer(Vector3 end)
    {
        if (Vector3.Dot(end - transform.position, transform.forward) <= 0f)
        {
            return;
        }

        Instantiate(tracerPrefab, transform.position, Quaternion.identity).Launch(end);
    }

    public void PlayImpact(RaycastHit hit)
    {
        Enemy enemy = hit.collider.GetComponentInParent<Enemy>();
        bool isBlood = GameSettings.Blood && enemy != null && enemy.Bleeds;

        Instantiate(isBlood ? bloodImpactPrefab : impactPrefab, hit.point, Quaternion.LookRotation(hit.normal));
    }
}
