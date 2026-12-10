using UnityEngine;

[CreateAssetMenu(menuName = "Game/Weapon Data", fileName = "WeaponData")]
public class WeaponData : ScriptableObject
{
    [SerializeField] private string displayName;
    [SerializeField] private Weapon prefab;
    [SerializeField] private AmmoType ammoType;
    [SerializeField] private int magazineSize = 6;
    [Tooltip("The weapon is its own ammo (grenades): can't be equipped when there is none left")]
    [SerializeField] private bool isThrowable;
    [Tooltip("Number key that selects this weapon")]
    [SerializeField] private int slot;

    public string DisplayName => displayName;
    public Weapon Prefab => prefab;
    public AmmoType AmmoType => ammoType;
    public int MagazineSize => magazineSize;
    public bool IsThrowable => isThrowable;
    public int Slot => slot;
}