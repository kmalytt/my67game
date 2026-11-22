using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Один слот інвентаря на UI: клік, ПКМ, drag & drop, підсвітка під курсором
public class InventorySlotUI : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] int index;
    [SerializeField] Image frame;
    [SerializeField] Image icon;
    [SerializeField] Text count;

    InventoryUI ui;

    public int Index => index;

    public void Init(InventoryUI owner)
    {
        ui = owner;
    }

    public void Show(InventorySlot slot)
    {
        bool has = slot != null && !slot.IsEmpty;
        icon.enabled = has;
        icon.sprite = has ? slot.item.icon : null;
        if (has) InventoryUI.FitIcon(icon, slot.item.icon);
        count.text = has && slot.count > 1 ? slot.count.ToString() : "";
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.dragging || ui == null) return;
        // Відкритий Ящик для продажу: клік перекладає предмет у ящик
        if (eventData.button == PointerEventData.InputButton.Left && ShippingUI.TryHandleInventoryClick(index)) return;
        if (eventData.button == PointerEventData.InputButton.Left && InventoryManager.IsHotbar(index))
            InventoryManager.Instance.SelectHotbar(index);
        else if (eventData.button == PointerEventData.InputButton.Right)
            InventoryManager.Instance.SplitHalf(index);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || ui == null) return;
        ui.BeginDrag(index);
    }

    public void OnDrag(PointerEventData eventData) { }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (ui != null) ui.EndDrag();
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (ui != null) ui.DropOn(index);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (ui != null && ui.SlotHover != null) frame.sprite = ui.SlotHover;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (ui != null && ui.SlotNormal != null) frame.sprite = ui.SlotNormal;
    }
}
