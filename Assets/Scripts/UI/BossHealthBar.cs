using UnityEngine;

public class BossHealthBar : MonoBehaviour
{
    [SerializeField] private Boss boss;
    [SerializeField] private GameObject panel;
    [SerializeField] private RectTransform fill;

    private void Update()
    {
        if (boss.SeesPlayer || boss.Health < boss.MaxHealth)
        {
            panel.SetActive(true);
        }

        fill.anchorMax = new Vector2(boss.Health / boss.MaxHealth, 1f);
    }
}