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

    // Реальний ліміт стаку: 1 для нестакованих, не більше 50 для решти
    public int MaxStack => isStackable ? Mathf.Clamp(maxStack, 1, InventoryManager.MaxStackLimit) : 1;
}
