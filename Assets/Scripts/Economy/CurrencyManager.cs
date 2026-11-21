using System;
using UnityEngine;

public enum CurrencyType { Gold, MoonShards }

// Валюта гравця: Золоті монети (основна) і Місячні уламки (рідкісна, на майбутнє).
// Об'єкт зберігається між сценами (DontDestroyOnLoad).
public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    [SerializeField, Min(0)] int startGold = 0;
    [SerializeField, Min(0)] int startMoonShards = 0;

    public int Gold { get; private set; }
    public int MoonShards { get; private set; }

    // (тип валюти, нове значення, зміна)
    public event Action<CurrencyType, int, int> OnCurrencyChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Gold = startGold;
        MoonShards = startMoonShards;
        if (transform.parent == null) DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public int Get(CurrencyType type) => type == CurrencyType.Gold ? Gold : MoonShards;

    public void Add(CurrencyType type, int amount)
    {
        if (amount <= 0) return;
        Set(type, Get(type) + amount, amount);
    }

    public bool CanAfford(CurrencyType type, int amount) => amount <= 0 || Get(type) >= amount;

    public bool TrySpend(CurrencyType type, int amount)
    {
        if (amount <= 0) return true;
        if (!CanAfford(type, amount)) return false;
        Set(type, Get(type) - amount, -amount);
        return true;
    }

    public void AddGold(int amount) => Add(CurrencyType.Gold, amount);
    public bool TrySpendGold(int amount) => TrySpend(CurrencyType.Gold, amount);

    void Set(CurrencyType type, int value, int delta)
    {
        if (type == CurrencyType.Gold) Gold = value; else MoonShards = value;
        OnCurrencyChanged?.Invoke(type, value, delta);
    }
}
