using System.Collections.Generic;
using UnityEngine;

public class GrenadeProjectile : MonoBehaviour
{
    [SerializeField] private float fuseTime = 3f;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float damage = 100f;
    [SerializeField] private GameObject explosionEffect;
    [SerializeField] private AudioClip explosionSound;

    private const float ExplosionShake = 0.7f;
    private const float ExplosionShakeRadius = 15f;

    private float _timer;

    private void Start()
    {
        _timer = fuseTime;
    }

    private void Update()
    {
        _timer -= Time.deltaTime;

        if (_timer <= 0f)
        {
            Explode();
        }
    }

    private void Explode()
    {
        Sound.PlayAt(explosionSound, transform.position);
        CameraShake.AddAt(transform.position, ExplosionShake, ExplosionShakeRadius);

        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }

        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        var damagedTargets = new HashSet<IDamageable>();

        foreach (Collider col in colliders)
        {
            IDamageable target = col.GetComponentInParent<IDamageable>();

            if (target != null && damagedTargets.Add(target))
            {
                target.TakeDamage(damage);
            }
        }

        Destroy(gameObject);
    }
}