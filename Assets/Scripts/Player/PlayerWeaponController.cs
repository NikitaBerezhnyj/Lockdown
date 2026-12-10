using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerInventory))]
public class PlayerWeaponController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Camera weaponCamera;
    [SerializeField] private Transform weaponHolder;

    [Header("Starting loadout")]
    [SerializeField] private WeaponData startingWeapon;
    [SerializeField] private int startingAmmo = 24;
    [SerializeField] private WeaponData startingThrowable;

    [Header("Aiming")]
    [SerializeField] private float aimFieldOfView = 40f;
    [SerializeField] private Vector3 aimOffset = new Vector3(-0.2f, 0.25f, 0f);
    [SerializeField] private float aimSpeed = 12f;

    private const float AutoSwitchFireDelay = 0.5f;

    private PlayerInventory _inventory;
    private readonly Dictionary<WeaponState, Weapon> _instances = new Dictionary<WeaponState, Weapon>();
    private Weapon _currentWeapon;
    private bool _isAiming;
    private float _defaultFieldOfView;
    private Vector3 _defaultHolderPosition;
    private Quaternion _defaultHolderRotation;
    private Vector3 _aimHolderPosition;
    private WeaponMotion _motion;

    public Weapon CurrentWeapon => _currentWeapon;

    private void Awake()
    {
        _inventory = GetComponent<PlayerInventory>();
        _defaultFieldOfView = playerCamera.fieldOfView;
        _defaultHolderPosition = weaponHolder.localPosition;
        _defaultHolderRotation = weaponHolder.localRotation;
        _aimHolderPosition = _defaultHolderPosition;
        _motion = new WeaponMotion(GetComponent<PlayerMovement>());
    }

    private void OnEnable()
    {
        _inventory.WeaponAdded += HandleWeaponAdded;
    }

    private void OnDisable()
    {
        _inventory.WeaponAdded -= HandleWeaponAdded;
    }

    private void Start()
    {
        foreach (WeaponState state in _inventory.State.Weapons)
        {
            SpawnWeapon(state);
        }

        Equip(_inventory.State.CurrentWeaponIndex);

        if (_inventory.State.Weapons.Count == 0 && startingWeapon != null)
        {
            _inventory.AddWeapon(startingWeapon, startingAmmo);
        }

        if (startingThrowable != null)
        {
            _inventory.AddWeapon(startingThrowable, 0);
        }
    }

    private void Update()
    {
        float targetFieldOfView = _isAiming ? aimFieldOfView : _defaultFieldOfView;
        Vector3 targetPosition = _isAiming ? _defaultHolderPosition + aimOffset : _defaultHolderPosition;
        float blend = aimSpeed * Time.deltaTime;

        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFieldOfView, blend);
        weaponCamera.fieldOfView = playerCamera.fieldOfView;
        _aimHolderPosition = Vector3.Lerp(_aimHolderPosition, targetPosition, blend);

        _motion.Update(Time.deltaTime, _isAiming);
        weaponHolder.localPosition = _aimHolderPosition + _motion.Position;
        weaponHolder.localRotation = _defaultHolderRotation * _motion.Rotation;
    }

    public void SwitchWeapon(int direction)
    {
        int count = _inventory.State.Weapons.Count;

        for (int step = 1; step < count; step++)
        {
            int next = (_inventory.State.CurrentWeaponIndex + direction * step + count) % count;

            if (_inventory.State.CanEquip(_inventory.State.Weapons[next]))
            {
                Equip(next);
                return;
            }
        }
    }

    public void SelectSlot(int slot)
    {
        for (int index = 0; index < _inventory.State.Weapons.Count; index++)
        {
            if (_inventory.State.Weapons[index].Data.Slot == slot)
            {
                Equip(index);
                return;
            }
        }
    }

    public void ProcessFire(bool fire, bool alternateFire)
    {
        if (_currentWeapon == null)
        {
            return;
        }

        _isAiming = alternateFire && !_currentWeapon.HasAlternateFire;

        if (fire)
        {
            _currentWeapon.TryFire();
        }

        if (alternateFire)
        {
            _currentWeapon.TryAlternateFire();
        }

        SwitchAwayIfEmpty();
    }

    public void Reload()
    {
        if (_currentWeapon != null)
        {
            _currentWeapon.Reload();
        }
    }

    private void SwitchAwayIfEmpty()
    {
        WeaponState current = _inventory.State.Weapons[_inventory.State.CurrentWeaponIndex];

        if (_inventory.State.CanEquip(current))
        {
            return;
        }

        SwitchWeapon(-1);

        _currentWeapon.BlockFire(AutoSwitchFireDelay);
    }

    private void HandleFired()
    {
        _motion.Kick(_currentWeapon.Recoil);
    }

    private void HandleReloaded()
    {
        _motion.Dip(Weapon.ReloadDuration);
    }

    private void HandleWeaponAdded(WeaponState state)
    {
        SpawnWeapon(state);

        Equip(_inventory.State.Weapons.Count - 1);
    }

    private void SpawnWeapon(WeaponState state)
    {
        Weapon weapon = Instantiate(state.Data.Prefab, weaponHolder);
        weapon.Initialize(state, _inventory.State.Ammo, playerCamera);
        weapon.gameObject.SetActive(false);

        _instances.Add(state, weapon);
    }

    private void Equip(int index)
    {
        if (index < 0 || index >= _inventory.State.Weapons.Count)
        {
            return;
        }

        WeaponState state = _inventory.State.Weapons[index];
        Weapon weapon = _instances[state];

        if (weapon == _currentWeapon || !_inventory.State.CanEquip(state))
        {
            return;
        }

        if (_currentWeapon != null)
        {
            _currentWeapon.Fired -= HandleFired;
            _currentWeapon.Reloaded -= HandleReloaded;
            _currentWeapon.gameObject.SetActive(false);
        }

        _currentWeapon = weapon;
        _currentWeapon.Fired += HandleFired;
        _currentWeapon.Reloaded += HandleReloaded;
        _currentWeapon.gameObject.SetActive(true);
        _motion.Raise();
        _inventory.State.CurrentWeaponIndex = index;

        if (state.Data.IsThrowable && state.MagazineAmmo == 0)
        {
            weapon.Reload();
        }
    }
}