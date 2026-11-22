using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Група прайс-листа («Ліс», «Врожай», «Риба» …)
[Serializable]
public class PriceGroup
{
    public string title;
    public List<ItemData> items = new List<ItemData>();
}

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

    [Header("Прайс-лист / Ціни скупки")]
    [SerializeField] GameObject pricePanel;
    [SerializeField] Button priceToggle;
    [SerializeField] RectTransform priceContent;
    [SerializeField] GameObject priceHeaderTemplate;
    [SerializeField] GameObject priceRowTemplate;
    [SerializeField] List<PriceGroup> priceGroups = new List<PriceGroup>();
    bool priceBuilt;
    bool priceVisible = true;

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
        if (priceToggle != null) priceToggle.onClick.AddListener(() => { priceVisible = !priceVisible; ShowPrices(priceVisible); });
        if (priceHeaderTemplate != null) priceHeaderTemplate.SetActive(false);
        if (priceRowTemplate != null) priceRowTemplate.SetActive(false);
        if (pricePanel != null) pricePanel.SetActive(false);
    }

    void ShowPrices(bool show)
    {
        if (pricePanel == null) return;
        if (show && !priceBuilt) BuildPriceList();
        pricePanel.SetActive(show);
    }

    // Прайс-лист будується один раз: заголовки груп і рядки «іконка — назва — ціна»
    void BuildPriceList()
    {
        priceBuilt = true;
        foreach (var g in priceGroups)
        {
            var header = Instantiate(priceHeaderTemplate, priceContent);
            header.SetActive(true);
            header.GetComponentInChildren<Text>().text = g.title;
            foreach (var item in g.items)
            {
                if (item == null) continue;
                var row = Instantiate(priceRowTemplate, priceContent);
                row.SetActive(true);
                var img = row.transform.Find("Icon").GetComponent<Image>();
                img.sprite = item.icon;
                InventoryUI.FitIcon(img, item.icon);
                row.transform.Find("Name").GetComponent<Text>().text = item.displayName;
                row.transform.Find("Price").GetComponent<Text>().text = item.sellPrice.ToString();
            }
        }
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
        ShowPrices(priceVisible);
        Refresh();
    }

    protected override void OnClosed()
    {
        if (box != null) box.OnChanged -= Refresh;
        box = null;
        if (pricePanel != null) pricePanel.SetActive(false);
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
