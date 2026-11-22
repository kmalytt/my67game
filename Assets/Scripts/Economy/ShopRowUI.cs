using UnityEngine;
using UnityEngine.UI;

// Рядок крамниці: іконка, назва, опис, ціна, кнопка «Купити» (або замок «Рів. N»)
public class ShopRowUI : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] Text nameText;
    [SerializeField] Text descText;
    [SerializeField] Text priceText;
    [SerializeField] Button buyButton;
    [SerializeField] Text buyLabel;
    [SerializeField] Color priceColor = new Color(0.23f, 0.12f, 0.05f);
    [SerializeField] Color tooExpensiveColor = new Color(0.65f, 0.10f, 0.05f);
    [SerializeField] Color lockedColor = new Color(0.45f, 0.38f, 0.30f);

    ShopUI shop;
    ShopEntry entry;

    public ShopEntry Entry => entry;

    public void Setup(ShopEntry e, ShopUI owner)
    {
        entry = e;
        shop = owner;
        icon.sprite = e.item.icon;
        InventoryUI.FitIcon(icon, e.item.icon);
        nameText.text = e.item.displayName;
        descText.text = e.item.description;
        priceText.text = e.item.buyPrice.ToString();
        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(() => shop.Buy(entry));
    }

    public void Refresh(int shopLevel, int gold)
    {
        bool locked = shopLevel < entry.level;
        buyButton.interactable = !locked;
        if (buyLabel != null) buyLabel.text = locked ? $"Рів. {entry.level}" : "Купити";
        icon.color = locked ? new Color(1f, 1f, 1f, 0.45f) : Color.white;
        nameText.color = locked ? lockedColor : priceColor;
        priceText.color = locked ? lockedColor : (gold >= entry.item.buyPrice ? priceColor : tooExpensiveColor);
    }
}
