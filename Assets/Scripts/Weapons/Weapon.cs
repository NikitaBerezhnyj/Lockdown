using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] protected float damage = 10f;
    [SerializeField] protected float fireRate = 0.2f;
    [SerializeField] private bool autoReload;

    [Header("Sounds")]
    [SerializeField] private AudioClip fireSound;
    [SerializeField] private AudioClip reloadSound;
    [SerializeField] private AudioClip emptySound;
    [Tooltip("Played when a shot hits an enemy")]
    [SerializeField] private AudioClip hitSound;

    private const float EmptySoundInterval = 0.4f;

    private WeaponState _state;
    private AmmoPool _ammoPool;
    private float _nextFireTime;
    private int _hitSoundFrame = -1;

    protected Camera PlayerCamera { get; private set; }

    // Weapon is lowered for this long on reload and can't fire.
    public const float ReloadDuration = 0.5f;

    public WeaponData Data => _state?.Data;
    public int CurrentAmmo => _state != null ? _state.MagazineAmmo : 0;
    public int ReserveAmmo => (_state != null && _ammoPool != null) ? _ammoPool.Get(_state.Data.AmmoType) : 0;

    public virtual bool HasAlternateFire => false;
    // How hard the weapon kicks back on a shot, 0..1.
    public virtual float Recoil => 0.1f;

    public event System.Action Fired;
    public event System.Action Reloaded;

    public void Initialize(WeaponState state, AmmoPool ammoPool, Camera playerCamera)
    {
        _state = state;
        _ammoPool = ammoPool;
        PlayerCamera = playerCamera;
    }

    public void TryFire()
    {
        if (!CanFire())
        {
            PlayEmptySound();
            return;
        }

        Fire();
        SpendShot();
        Fired?.Invoke();
    }

    public void TryAlternateFire()
    {
        if (!HasAlternateFire || !CanFire())
        {
            return;
        }

        AlternateFire();
        SpendShot();
        Fired?.Invoke();
    }

    public void BlockFire(float seconds)
    {
        _nextFireTime = Mathf.Max(_nextFireTime, Time.time + seconds);
    }

    private bool CanFire()
    {
        return Time.time >= _nextFireTime && _state != null && _state.MagazineAmmo > 0;
    }

    private void PlayEmptySound()
    {
        if (Time.time < _nextFireTime)
        {
            return;
        }

        _nextFireTime = Time.time + EmptySoundInterval;
        Sound.Play(emptySound);
    }

    private void SpendShot()
    {
        Sound.Play(fireSound);
        _state.MagazineAmmo--;
        _nextFireTime = Time.time + fireRate;

        if (autoReload && _state.MagazineAmmo <= 0)
        {
            Reload();
        }
    }

    protected virtual void ApplyHit(RaycastHit hit)
    {
        Debug.Log($"Hit: {hit.collider.name}");

        IDamageable target = hit.collider.GetComponentInParent<IDamageable>();

        if (target != null)
        {
            target.TakeDamage(damage);
        }

        if (target is Enemy)
        {
            PlayHitSound();
        }
    }

    // Once per frame, so the shotgun's pellets give one hit sound, not a burst.
    private void PlayHitSound()
    {
        if (_hitSoundFrame != Time.frameCount)
        {
            _hitSoundFrame = Time.frameCount;
            Sound.Play(hitSound);
        }
    }

    protected Vector3 GetSpreadDirection(float spread)
    {
        Vector3 direction = PlayerCamera.transform.forward;

        direction += PlayerCamera.transform.right * Random.Range(-spread, spread) / 100f;
        direction += PlayerCamera.transform.up * Random.Range(-spread, spread) / 100f;

        return direction.normalized;
    }

    protected virtual void AlternateFire()
    {
    }

    public virtual void Reload()
    {
        if (_state == null)
        {
            return;
        }

        int missing = _state.Data.MagazineSize - _state.MagazineAmmo;

        if (missing <= 0)
        {
            return;
        }

        int loaded = _ammoPool.Take(_state.Data.AmmoType, missing);

        if (loaded <= 0)
        {
            return;
        }

        _state.MagazineAmmo += loaded;
        Sound.Play(reloadSound);
        BlockFire(ReloadDuration);
        Reloaded?.Invoke();
    }

    protected abstract void Fire();
}