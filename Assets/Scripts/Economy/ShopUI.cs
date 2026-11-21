using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Вікно крамниці: товари з іконкою, назвою, описом, ціною та кнопкою «Купити»
public class ShopUI : GameWindow
{
    public static ShopUI Instance { get; private set; }

    [SerializeField] Text titleText;
    [SerializeField] Text goldText;
    [SerializeField] RectTransform listContent;
    [SerializeField] ShopRowUI rowTemplate;
    [SerializeField] Button closeButton;

    readonly List<ShopRowUI> rows = new List<ShopRowUI>();
    TraderInteract trader;

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        if (rowTemplate != null) rowTemplate.gameObject.SetActive(false);
        if (closeButton != null) closeButton.onClick.AddListener(Close);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (Instance == this) Instance = null;
    }

    public void Open(TraderInteract target)
    {
        trader = target;
        Show(target.transform);
        titleText.text = $"Крамниця — {target.MerchantName}";
        foreach (var r in rows) if (r != null) Destroy(r.gameObject);
        rows.Clear();
        foreach (var item in target.Stock)
        {
            if (item == null) continue;
            var row = Instantiate(rowTemplate, listContent);
            row.gameObject.SetActive(true);
            row.name = "Row_" + item.id;
            row.Setup(item, this);
            rows.Add(row);
        }
        Refresh();
    }

    protected override void OnClosed()
    {
        trader = null;
    }

    protected override void Update()
    {
        base.Update();
        if (!IsOpen) return;
        if (trader != null && !trader.IsOpenNow)
        {
            UIToast.Show($"{trader.MerchantName}: «Вже пізно, крамниця зачиняється до ранку!»", 3f);
            Close();
            return;
        }
        Refresh();
    }

    void Refresh()
    {
        int gold = CurrencyManager.Instance != null ? CurrencyManager.Instance.Gold : 0;
        goldText.text = gold.ToString();
        foreach (var r in rows) if (r != null) r.SetAffordable(gold >= r.Item.buyPrice);
    }

    public void Buy(ItemData item)
    {
        var cm = CurrencyManager.Instance;
        var inv = InventoryManager.Instance;
        if (item == null || cm == null || inv == null) return;
        if (!cm.CanAfford(CurrencyType.Gold, item.buyPrice))
        {
            UIToast.Show($"Недостатньо золота: «{item.displayName}» коштує {item.buyPrice}, у вас {cm.Gold}.");
            return;
        }
        if (inv.SpaceFor(item) < 1)
        {
            UIToast.Show("Немає вільного місця в інвентарі.");
            return;
        }
        cm.TrySpendGold(item.buyPrice);
        inv.AddItem(item, 1);
        UIToast.Show($"Куплено: {item.displayName} за {item.buyPrice} золота.");
        Refresh();
    }
}
