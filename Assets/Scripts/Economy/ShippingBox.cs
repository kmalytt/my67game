using System;
using UnityEngine;

// Ящик для продажу: 6 слотів; «Продати все» перетворює предмети на Золоті монети за sellPrice
public class ShippingBox : Interactable
{
    public const int Size = 6;

    readonly InventorySlot[] slots = new InventorySlot[Size];

    public event Action OnChanged;
    public static bool FirstSaleDone { get; private set; }

    void Awake()
    {
        for (int i = 0; i < Size; i++) slots[i] = new InventorySlot();
        FirstSaleDone = false;
    }

    public InventorySlot GetSlot(int index) => slots[index];

    public int TotalValue
    {
        get
        {
            int total = 0;
            foreach (var s in slots) if (!s.IsEmpty) total += s.item.sellPrice * s.count;
            return total;
        }
    }

    public override void Interact(Character character)
    {
        if (ShippingUI.Instance != null) ShippingUI.Instance.Open(this);
    }

    // Перекладає стак зі слоту інвентаря в ящик (у вказаний слот, якщо можна)
    public bool PutFromInventory(int inventoryIndex, int targetSlot = -1)
    {
        var inv = InventoryManager.Instance;
        if (inv == null) return false;
        var s = inv.GetSlot(inventoryIndex);
        if (s.IsEmpty) return false;
        if (!s.item.CanBeSold)
        {
            UIToast.Show($"«{s.item.displayName}» не можна продати.");
            return false;
        }
        int moved = AddToBox(s.item, s.count, targetSlot);
        if (moved <= 0)
        {
            UIToast.Show("Ящик для продажу заповнений.");
            return false;
        }
        inv.RemoveFromSlot(inventoryIndex, moved);
        OnChanged?.Invoke();
        return true;
    }

    int AddToBox(ItemData item, int amount, int target)
    {
        int max = item.MaxStack, left = amount;
        if (target >= 0 && target < Size)
        {
            var t = slots[target];
            if (t.IsEmpty) { int add = Mathf.Min(max, left); t.item = item; t.count = add; left -= add; }
            else if (t.item == item && item.isStackable) { int add = Mathf.Min(max - t.count, left); t.count += add; left -= add; }
        }
        if (item.isStackable)
        {
            foreach (var t in slots)
            {
                if (left <= 0) break;
                if (t.IsEmpty || t.item != item || t.count >= max) continue;
                int add = Mathf.Min(max - t.count, left); t.count += add; left -= add;
            }
        }
        foreach (var t in slots)
        {
            if (left <= 0) break;
            if (!t.IsEmpty) continue;
            int add = Mathf.Min(max, left); t.item = item; t.count = add; left -= add;
        }
        return amount - left;
    }

    // Повертає предмети зі слоту ящика в інвентар
    public bool ReturnToInventory(int index)
    {
        var inv = InventoryManager.Instance;
        var s = slots[index];
        if (inv == null || s.IsEmpty) return false;
        int left = inv.AddItem(s.item, s.count);
        if (left == s.count)
        {
            UIToast.Show("Немає вільного місця в інвентарі.");
            return false;
        }
        s.count = left;
        if (s.count <= 0) s.Clear();
        OnChanged?.Invoke();
        return true;
    }

    // «Продати все»: предмети зникають, гравець отримує золото
    public int SellAll()
    {
        int total = TotalValue;
        if (total <= 0)
        {
            UIToast.Show("Ящик порожній — покладіть предмети для продажу.");
            return 0;
        }
        int count = 0;
        foreach (var s in slots) { if (!s.IsEmpty) count += s.count; s.Clear(); }
        if (CurrencyManager.Instance != null) CurrencyManager.Instance.AddGold(total);
        OnChanged?.Invoke();
        UIToast.Show($"Продано {count} шт. — отримано {total} золота!", 3f);
        FirstSaleDone = true;
        if (MailManager.Instance != null) MailManager.Instance.OnItemsSold();
        return total;
    }
}
