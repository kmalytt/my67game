using System.Collections.Generic;
using UnityEngine;

// Звичайний Торговець: крамниця відкрита з 07:00 до 20:00, вночі — зачинено до ранку
public class TraderInteract : Interactable
{
    [SerializeField] string merchantName = "Торговець";
    [SerializeField] List<ItemData> stock = new List<ItemData>();
    [SerializeField, Range(0f, 24f)] float openHour = 7f;
    [SerializeField, Range(0f, 24f)] float closeHour = 20f;

    public string MerchantName => merchantName;
    public IReadOnlyList<ItemData> Stock => stock;
    public float OpenHour => openHour;

    public bool IsOpenNow
    {
        get
        {
            var tm = TimeManager.Instance;
            if (tm == null) return true;
            return tm.Hour >= openHour && tm.Hour < closeHour;
        }
    }

    public override void Interact(Character character)
    {
        if (!IsOpenNow)
        {
            UIToast.Show($"{merchantName}: «Крамниця зачинена до ранку. Приходь після {Mathf.FloorToInt(openHour):00}:00!»", 3.5f);
            return;
        }
        if (ShopUI.Instance != null) ShopUI.Instance.Open(this);
    }
}
