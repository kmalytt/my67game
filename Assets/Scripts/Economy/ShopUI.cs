using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Вікно крамниці: рівень крамниці і шкала обороту, товари з іконкою, назвою, описом, ціною та «Купити».
// Товари вищих рівнів видно, але вони заблоковані до відкриття рівня.
public class ShopUI : GameWindow
{
    public static ShopUI Instance { get; private set; }

    [SerializeField] Text titleText;
    [SerializeField] Text goldText;
    [SerializeField] Text levelText;
    [SerializeField] Text progressText;
    [SerializeField] RectTransform progressFill;
    [SerializeField] float progressWidth = 120f;
    [SerializeField] RectTransform listContent;
    [SerializeField] ScrollRect scroll;
    [SerializeField] ShopRowUI rowTemplate;
    [SerializeField] Button closeButton;

    readonly List<ShopRowUI> rows = new List<ShopRowUI>();
    TraderInteract trader;
    int shownLevel = -1;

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
        titleText.text = target.MerchantName;
        foreach (var r in rows) if (r != null) Destroy(r.gameObject);
        rows.Clear();
        foreach (var entry in target.Stock)
        {
            if (entry == null || entry.item == null) continue;
            var row = Instantiate(rowTemplate, listContent);
            row.gameObject.SetActive(true);
            row.name = "Row_" + entry.item.id;
            row.Setup(entry, this);
            rows.Add(row);
        }
        shownLevel = -1;
        if (scroll != null) scroll.verticalNormalizedPosition = 1f;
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
        if (trader == null) return;
        int gold = CurrencyManager.Instance != null ? CurrencyManager.Instance.Gold : 0;
        goldText.text = gold.ToString();

        int level = trader.Level;
        levelText.text = $"Рівень крамниці: {level}";
        trader.LevelRange(out int from, out int next);
        float k;
        if (next < 0)
        {
            progressText.text = "Максимальний рівень — усі товари відкриті";
            k = 1f;
        }
        else
        {
            progressText.text = $"Оборот: {trader.Turnover} / {next} золота до рівня {level + 1}";
            k = Mathf.Clamp01((trader.Turnover - from) / (float)Mathf.Max(1, next - from));
        }
        if (progressFill != null) progressFill.sizeDelta = new Vector2(Mathf.Round(progressWidth * k), progressFill.sizeDelta.y);

        foreach (var r in rows) if (r != null) r.Refresh(level, gold);
        shownLevel = level;
    }

    public void Buy(ShopEntry entry)
    {
        var item = entry != null ? entry.item : null;
        var cm = CurrencyManager.Instance;
        var inv = InventoryManager.Instance;
        if (item == null || cm == null || inv == null || trader == null) return;
        if (trader.Level < entry.level)
        {
            UIToast.Show($"«{item.displayName}» відкриється на рівні крамниці {entry.level}.");
            return;
        }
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
