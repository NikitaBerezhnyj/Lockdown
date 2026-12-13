using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerWeaponController))]
public class PlayerKick : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float damage = 15f;
    [SerializeField] private float range = 2f;
    [SerializeField] private float cooldown = 0.6f;

    [Header("Swing")]
    [SerializeField] private float windupTime = 0.1f;
    [SerializeField] private float strikeTime = 0.08f;
    [SerializeField] private float returnTime = 0.22f;
    [SerializeField] private Vector3 windupOffset = new Vector3(0.3f, 0.1f, -0.3f);
    [SerializeField] private Vector3 windupRotation = new Vector3(-8f, 15f, -20f);
    [SerializeField] private Vector3 strikeOffset = new Vector3(-0.5f, -0.15f, 0.5f);
    [SerializeField] private Vector3 strikeRotation = new Vector3(5f, -25f, 30f);

    [Header("Sounds")]
    [SerializeField] private AudioClip swingSound;
    [SerializeField] private AudioClip hitSound;

    private PlayerWeaponController _weaponController;
    private float _nextKickTime;

    private float SwingTime => windupTime + strikeTime + returnTime;

    // Raised when a kick lands on something that can be damaged.
    public event Action<IDamageable> Struck;

    private void Awake()
    {
        _weaponController = GetComponent<PlayerWeaponController>();
    }

    public void TryKick()
    {
        Weapon weapon = _weaponController.CurrentWeapon;

        if (Time.time < _nextKickTime || weapon == null)
        {
            return;
        }

        // Never shorter than the swing, so a new one cannot start from a half-moved weapon.
        _nextKickTime = Time.time + Mathf.Max(cooldown, SwingTime);
        StartCoroutine(Swing(weapon));
    }

    // The kick is a quick blow with the weapon in hand.
    private IEnumerator Swing(Weapon weapon)
    {
        weapon.BlockFire(SwingTime);

        Transform model = weapon.transform;
        Vector3 restPosition = model.localPosition;
        Quaternion restRotation = model.localRotation;

        yield return MoveTo(model, restPosition + windupOffset, Quaternion.Euler(windupRotation) * restRotation, windupTime);
        Sound.Play(swingSound);
        yield return MoveTo(model, restPosition + strikeOffset, Quaternion.Euler(strikeRotation) * restRotation, strikeTime);

        Hit();

        yield return MoveTo(model, restPosition, restRotation, returnTime);
    }

    private static IEnumerator MoveTo(Transform model, Vector3 position, Quaternion rotation, float duration)
    {
        Vector3 startPosition = model.localPosition;
        Quaternion startRotation = model.localRotation;

        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            float progress = Mathf.SmoothStep(0f, 1f, time / duration);
            model.localPosition = Vector3.Lerp(startPosition, position, progress);
            model.localRotation = Quaternion.Slerp(startRotation, rotation, progress);

            yield return null;
        }

        model.localPosition = position;
        model.localRotation = rotation;
    }

    private void Hit()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, range, ~0, QueryTriggerInteraction.Ignore))
        {
            Sound.Play(hitSound);

            IDamageable target = hit.collider.GetComponentInParent<IDamageable>();

            if (target != null)
            {
                target.TakeDamage(damage);
                Struck?.Invoke(target);
            }
        }
    }
}