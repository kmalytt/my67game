using UnityEngine;

public enum ItemType { Tool, Resource, Consumable, Seed, Material, Misc }
public enum ToolType { None, Axe, Pickaxe, Hoe, WateringCan, Scythe, FishingRod }

// Опис предмета гри (ScriptableObject): Assets > Create > Game > Item Data
[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Item Data")]
public class ItemData : ScriptableObject
{
    public string id;
    public string displayName;
    [TextArea] public string description;
    public Sprite icon;
    public ItemType itemType = ItemType.Resource;
    public ToolType toolType = ToolType.None;
    public bool isStackable = true;
    [Min(1)] public int maxStack = 50;

    [Header("Економіка (золото)")]
    [Tooltip("Скільки золота дає Ящик для продажу за 1 шт. (0 — не продається)")]
    [Min(0)] public int sellPrice;
    [Tooltip("Ціна в крамниці Торговця за 1 шт.")]
    [Min(0)] public int buyPrice;

    [Header("Посадка (необов'язково)")]
    [Tooltip("Префаб, який висаджується на клітинку перед гравцем (наприклад, саджанець дерева)")]
    public GameObject plantPrefab;

    // Реальний ліміт стаку: 1 для нестакованих, не більше 50 для решти
    public bool CanBeSold => sellPrice > 0;

    public int MaxStack => isStackable ? Mathf.Clamp(maxStack, 1, InventoryManager.MaxStackLimit) : 1;
}
