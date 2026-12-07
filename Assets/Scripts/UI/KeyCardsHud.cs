using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class KeyCardsHud : MonoBehaviour
{
    [SerializeField] private PlayerKeyCards keyCards;
    [SerializeField] private TMP_Text label;

    private void OnEnable()
    {
        keyCards.Changed += Refresh;
        Localization.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        keyCards.Changed -= Refresh;
        Localization.Changed -= Refresh;
    }

    private void Refresh()
    {
        List<string> names = new List<string>();

        foreach (KeyCardType type in Enum.GetValues(typeof(KeyCardType)))
        {
            if (keyCards.Has(type))
            {
                names.Add(Localization.Get(type.ToString()));
            }
        }

        label.text = names.Count > 0 ? $"{Localization.Get("Key cards")}: {string.Join(", ", names)}" : string.Empty;
    }
}