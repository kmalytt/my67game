using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InventorySlot
{
    public ItemData item;
    public int count;

    public bool IsEmpty => item == null || count <= 0;

    public void Clear()
    {
        item = null;
        count = 0;
    }
}

// 22 слоти: 0–6 хотбар, 7–21 рюкзак (3x5). Стак не більше 50.
public class InventoryManager : MonoBehaviour
{
    public const int HotbarSize = 7;
    public const int BackpackSize = 15;
    public const int TotalSlots = HotbarSize + BackpackSize;
    public const int MaxStackLimit = 50;

    [Serializable]
    public struct StartingItem
    {
        public ItemData item;
        public int count;
        public int slot;
    }

    public static InventoryManager Instance { get; private set; }

    [SerializeField] List<StartingItem> startingItems = new List<StartingItem>();

    readonly InventorySlot[] slots = new InventorySlot[TotalSlots];
    int selectedHotbarIndex;

    public event Action OnInventoryChanged;
    public event Action<int> OnSelectedHotbarChanged;

    public int SelectedHotbarIndex => selectedHotbarIndex;
    public InventorySlot SelectedSlot => slots[selectedHotbarIndex];
    public ItemData SelectedItem => SelectedSlot.IsEmpty ? null : SelectedSlot.item;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        for (int i = 0; i < TotalSlots; i++) slots[i] = new InventorySlot();
        foreach (var s in startingItems)
        {
            if (s.item == null || s.slot < 0 || s.slot >= TotalSlots) continue;
            slots[s.slot].item = s.item;
            slots[s.slot].count = Mathf.Clamp(s.count, 1, s.item.MaxStack);
        }
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        if (PauseMenu.IsPaused) return;
        for (int i = 0; i < HotbarSize; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i)) SelectHotbar(i);
        }

        // Коліщатко у вікнах (крамниця, прайс-лист) прокручує список, а не хотбар
        float wheel = GameWindow.AnyOpen ? 0f : Input.mouseScrollDelta.y;
        if (wheel > 0.01f) SelectHotbar((selectedHotbarIndex - 1 + HotbarSize) % HotbarSize);
        else if (wheel < -0.01f) SelectHotbar((selectedHotbarIndex + 1) % HotbarSize);
    }

    public static bool IsHotbar(int index) => index >= 0 && index < HotbarSize;
    static bool Valid(int index) => index >= 0 && index < TotalSlots;

    public InventorySlot GetSlot(int index) => slots[index];

    public void SelectHotbar(int index)
    {
        index = Mathf.Clamp(index, 0, HotbarSize - 1);
        if (index == selectedHotbarIndex) return;
        selectedHotbarIndex = index;
        OnSelectedHotbarChanged?.Invoke(index);
    }

    public bool HasToolSelected(ToolType tool)
    {
        var item = SelectedItem;
        return item != null && item.itemType == ItemType.Tool && item.toolType == tool;
    }

    // Додає предмет; повертає кількість, що не вмістилась
    public int AddItem(ItemData item, int amount)
    {
        if (item == null || amount <= 0) return amount;
        int max = item.MaxStack;
        int start = amount;

        if (item.isStackable)
        {
            for (int i = 0; i < TotalSlots && amount > 0; i++)
            {
                var s = slots[i];
                if (s.IsEmpty || s.item != item || s.count >= max) continue;
                int add = Mathf.Min(max - s.count, amount);
                s.count += add;
                amount -= add;
            }
        }
        for (int i = 0; i < TotalSlots && amount > 0; i++)
        {
            var s = slots[i];
            if (!s.IsEmpty) continue;
            int add = Mathf.Min(max, amount);
            s.item = item;
            s.count = add;
            amount -= add;
        }

        if (amount != start) OnInventoryChanged?.Invoke();
        return amount;
    }

    // Витрачає кількість предметів з активного слоту хотбару
    public bool ConsumeSelected(int amount = 1)
    {
        var s = SelectedSlot;
        if (s.IsEmpty || amount <= 0 || s.count < amount) return false;
        s.count -= amount;
        if (s.count <= 0) s.Clear();
        OnInventoryChanged?.Invoke();
        return true;
    }

    // Скільки штук цього предмета ще влізе в інвентар
    public int SpaceFor(ItemData item)
    {
        if (item == null) return 0;
        int max = item.MaxStack, space = 0;
        foreach (var s in slots)
        {
            if (s.IsEmpty) space += max;
            else if (item.isStackable && s.item == item) space += Mathf.Max(0, max - s.count);
        }
        return space;
    }

    // Забирає кількість зі слоту (наприклад, при перекладанні в Ящик для продажу)
    public bool RemoveFromSlot(int index, int amount)
    {
        if (!Valid(index) || amount <= 0) return false;
        var s = slots[index];
        if (s.IsEmpty || s.count < amount) return false;
        s.count -= amount;
        if (s.count <= 0) s.Clear();
        OnInventoryChanged?.Invoke();
        return true;
    }

    public int CountOf(ItemData item)
    {
        int total = 0;
        foreach (var s in slots) if (!s.IsEmpty && s.item == item) total += s.count;
        return total;
    }

    // Перетягування: об'єднує однакові стаки, інакше міняє слоти місцями
    public void MoveOrMerge(int from, int to)
    {
        if (from == to || !Valid(from) || !Valid(to)) return;
        var a = slots[from];
        var b = slots[to];
        if (a.IsEmpty) return;

        if (!b.IsEmpty && b.item == a.item && a.item.isStackable && b.count < a.item.MaxStack)
        {
            int moved = Mathf.Min(a.item.MaxStack - b.count, a.count);
            b.count += moved;
            a.count -= moved;
            if (a.count <= 0) a.Clear();
        }
        else
        {
            (a.item, b.item) = (b.item, a.item);
            (a.count, b.count) = (b.count, a.count);
        }
        OnInventoryChanged?.Invoke();
    }

    // ПКМ: половина стаку переходить у перший вільний слот (спершу в тому ж розділі)
    public bool SplitHalf(int index)
    {
        if (!Valid(index)) return false;
        var s = slots[index];
        if (s.IsEmpty || s.count < 2 || !s.item.isStackable) return false;

        int target = IsHotbar(index) ? FindEmpty(0, HotbarSize) : FindEmpty(HotbarSize, TotalSlots);
        if (target < 0) target = IsHotbar(index) ? FindEmpty(HotbarSize, TotalSlots) : FindEmpty(0, HotbarSize);
        if (target < 0) return false;

        int half = s.count / 2;
        slots[target].item = s.item;
        slots[target].count = half;
        s.count -= half;
        OnInventoryChanged?.Invoke();
        return true;
    }

    int FindEmpty(int from, int to)
    {
        for (int i = from; i < to; i++) if (slots[i].IsEmpty) return i;
        return -1;
    }
}
