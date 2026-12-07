using TMPro;
using UnityEngine;

public class PlayerState : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text armorText;

    private void Update()
    {
        var healthpoints = playerHealth.Health;
        var maxHealthpoints = playerHealth.MaxHealth;
        var armor = playerHealth.Armor;
        var maxArmor = playerHealth.MaxArmor;

        healthText.text = $"HP: {healthpoints} / {maxHealthpoints}";
        armorText.text = $"{Localization.Get("Armor")}: {armor} / {maxArmor}";
    }
}
