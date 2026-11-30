using UnityEngine;

public class GrenadeWeapon : Weapon
{
    [SerializeField] private GameObject grenadePrefab;
    [SerializeField] private Transform throwPoint;
    [SerializeField] private float throwSpeed = 16f;
    [SerializeField] private float weakThrowSpeed = 7f;
    [SerializeField] private float throwLift = 2.5f;

    protected override bool HasAlternateFire => true;

    private void Awake()
    {
        if (grenadePrefab == null)
        {
            Debug.LogError($"{name}: grenadePrefab is not assigned", this);
        }
    }

    protected override void Fire() => Throw(throwSpeed);

    protected override void AlternateFire() => Throw(weakThrowSpeed);

    private void Throw(float speed)
    {
        Vector3 spawnPosition = throwPoint != null
            ? throwPoint.position
            : PlayerCamera.transform.position + PlayerCamera.transform.forward * 0.3f;

        GameObject grenade = Instantiate(grenadePrefab, spawnPosition, PlayerCamera.transform.rotation);

        if (grenade.TryGetComponent<Rigidbody>(out var rb))
        {
            Vector3 velocity = PlayerCamera.transform.forward * speed + Vector3.up * throwLift;
            rb.AddForce(velocity, ForceMode.VelocityChange);
        }
    }
}