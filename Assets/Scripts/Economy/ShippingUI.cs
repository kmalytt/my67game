using UnityEngine;
using UnityEngine.UI;

// Вікно Ящика для продажу: 6 слотів, загальна виручка, кнопка «Продати все».
// Поки вікно відкрите, рюкзак теж відкритий: клік по предмету інвентаря кладе його в ящик.
public class ShippingUI : GameWindow
{
    public static ShippingUI Instance { get; private set; }

    [SerializeField] ShippingSlotUI[] slotViews;
    [SerializeField] Text totalText;
    [SerializeField] Button sellButton;
    [SerializeField] Button closeButton;
    [SerializeField] Sprite slotNormal;
    [SerializeField] Sprite slotHover;

    ShippingBox box;

    public ShippingBox Box => box;
    public Sprite SlotNormal => slotNormal;
    public Sprite SlotHover => slotHover;
    public static bool IsActive => Instance != null && Instance.IsOpen && Instance.box != null;

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        foreach (var v in slotViews) v.Init(this);
        if (sellButton != null) sellButton.onClick.AddListener(() => { if (box != null) box.SellAll(); });
        if (closeButton != null) closeButton.onClick.AddListener(Close);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (Instance == this) Instance = null;
    }

    public void Open(ShippingBox target)
    {
        if (box != null) box.OnChanged -= Refresh;
        box = target;
        box.OnChanged += Refresh;
        Show(target.transform);
        if (InventoryUI.Instance != null) InventoryUI.Instance.SetBackpack(true);
        Refresh();
    }

    protected override void OnClosed()
    {
        if (box != null) box.OnChanged -= Refresh;
        box = null;
        if (InventoryUI.Instance != null) InventoryUI.Instance.SetBackpack(false);
    }

    public void Refresh()
    {
        if (box == null) return;
        for (int i = 0; i < slotViews.Length && i < ShippingBox.Size; i++) slotViews[i].Show(box.GetSlot(i));
        totalText.text = "Разом: " + box.TotalValue;
    }

    // Клік по слоту інвентаря при відкритому ящику
    public static bool TryHandleInventoryClick(int inventoryIndex)
    {
        if (!IsActive) return false;
        Instance.box.PutFromInventory(inventoryIndex);
        return true;
    }
}
