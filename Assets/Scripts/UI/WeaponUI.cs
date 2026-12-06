using TMPro;
using UnityEngine;

public class WeaponUI : MonoBehaviour
{
    [SerializeField] private PlayerWeaponController weaponController;
    [SerializeField] private TMP_Text ammoText;

    private void Update()
    {
        Weapon weapon = weaponController.CurrentWeapon;

        ammoText.text = $"{weapon.CurrentAmmo} / {weapon.ReserveAmmo}";
    }
}