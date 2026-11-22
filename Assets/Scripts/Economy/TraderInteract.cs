using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ShopEntry
{
    public ItemData item;
    [Range(1, 3)] public int level = 1;
}

// Звичайний Торговець: крамниця відкрита з 07:00 до 20:00, вночі — зачинено до ранку.
// Рівні крамниці (1 → 2 → 3) відкриваються за оборотом золота: скільки витрачено на покупки + отримано з продажу.
public class TraderInteract : Interactable
{
    public const int MaxLevel = 3;

    [SerializeField] string merchantName = "Торговець";
    [SerializeField] List<ShopEntry> stock = new List<ShopEntry>();
    [SerializeField, Range(0f, 24f)] float openHour = 7f;
    [SerializeField, Range(0f, 24f)] float closeHour = 20f;
    [Tooltip("Оборот золота, потрібний для рівня 2 і рівня 3")]
    [SerializeField] int[] levelThresholds = { 100, 300 };

    int turnover;
    CurrencyManager subscribed;

    public string MerchantName => merchantName;
    public IReadOnlyList<ShopEntry> Stock => stock;
    public float OpenHour => openHour;
    public int Turnover => turnover;

    public int Level
    {
        get
        {
            int level = 1;
            for (int i = 0; i < levelThresholds.Length && level < MaxLevel; i++)
                if (turnover >= levelThresholds[i]) level = i + 2;
            return level;
        }
    }

    // Поріг попереднього і наступного рівня (для шкали прогресу); next = -1 на максимальному рівні
    public void LevelRange(out int from, out int next)
    {
        int lv = Level;
        from = lv <= 1 ? 0 : levelThresholds[lv - 2];
        next = lv >= MaxLevel ? -1 : levelThresholds[lv - 1];
    }

    public bool IsOpenNow
    {
        get
        {
            var tm = TimeManager.Instance;
            if (tm == null) return true;
            return tm.Hour >= openHour && tm.Hour < closeHour;
        }
    }

    void Update()
    {
        // Підписка на зміни золота (CurrencyManager може з'явитися пізніше)
        var cm = CurrencyManager.Instance;
        if (cm != subscribed)
        {
            if (subscribed != null) subscribed.OnCurrencyChanged -= OnCurrencyChanged;
            subscribed = cm;
            if (cm != null) cm.OnCurrencyChanged += OnCurrencyChanged;
        }
    }

    void OnDestroy()
    {
        if (subscribed != null) subscribed.OnCurrencyChanged -= OnCurrencyChanged;
    }

    void OnCurrencyChanged(CurrencyType type, int value, int delta)
    {
        if (type != CurrencyType.Gold || delta == 0) return;
        int before = Level;
        turnover += Mathf.Abs(delta);
        int after = Level;
        if (after > before)
            UIToast.Show($"Крамниця Торговця досягла рівня {after}! На прилавку з'явилися нові товари.", 4f);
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
