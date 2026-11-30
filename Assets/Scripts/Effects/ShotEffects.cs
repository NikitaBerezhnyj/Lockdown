using UnityEngine;

public class ShotEffects : MonoBehaviour
{
    [SerializeField] private Tracer tracerPrefab;
    [SerializeField] private GameObject muzzleFlashPrefab;
    [SerializeField] private ParticleSystem impactPrefab;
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
        Instantiate(impactPrefab, hit.point, Quaternion.LookRotation(hit.normal));
    }
}
