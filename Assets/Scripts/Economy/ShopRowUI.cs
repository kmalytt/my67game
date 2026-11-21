using UnityEngine;
using UnityEngine.UI;

// Рядок крамниці: іконка, назва, опис, ціна, кнопка «Купити»
public class ShopRowUI : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] Text nameText;
    [SerializeField] Text descText;
    [SerializeField] Text priceText;
    [SerializeField] Button buyButton;
    [SerializeField] Color priceColor = new Color(0.23f, 0.12f, 0.05f);
    [SerializeField] Color tooExpensiveColor = new Color(0.65f, 0.10f, 0.05f);

    ShopUI shop;
    public ItemData Item { get; private set; }

    public void Setup(ItemData item, ShopUI owner)
    {
        Item = item;
        shop = owner;
        icon.sprite = item.icon;
        InventoryUI.FitIcon(icon, item.icon);
        nameText.text = item.displayName;
        descText.text = item.description;
        priceText.text = item.buyPrice.ToString();
        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(() => shop.Buy(Item));
    }

    public void SetAffordable(bool affordable)
    {
        priceText.color = affordable ? priceColor : tooExpensiveColor;
    }
}
