using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Слот Ящика для продажу: клік — повернути предмет в інвентар;
// перетягування з інвентаря сюди — покласти; звідси на інвентар — повернути
public class ShippingSlotUI : MonoBehaviour, IPointerClickHandler, IDropHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] int index;
    [SerializeField] Image frame;
    [SerializeField] Image icon;
    [SerializeField] Text count;

    ShippingUI ui;
    bool dragging;

    public void Init(ShippingUI owner)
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
        if (eventData.dragging || ui == null || ui.Box == null) return;
        ui.Box.ReturnToInventory(index);
    }

    public void OnDrop(PointerEventData eventData)
    {
        var inv = InventoryUI.Instance;
        if (ui == null || ui.Box == null || inv == null || !InventoryUI.IsDragging) return;
        int from = inv.DragFromIndex;
        inv.EndDrag();
        if (from >= 0) ui.Box.PutFromInventory(from, index);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (ui == null || ui.Box == null || eventData.button != PointerEventData.InputButton.Left) return;
        var s = ui.Box.GetSlot(index);
        if (s.IsEmpty) return;
        dragging = true;
        if (InventoryUI.Instance != null) InventoryUI.Instance.ShowExternalDrag(s.item.icon, s.count);
    }

    public void OnDrag(PointerEventData eventData) { }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!dragging) return;
        dragging = false;
        if (InventoryUI.Instance != null) InventoryUI.Instance.HideExternalDrag();
        var target = eventData.pointerCurrentRaycast.gameObject;
        if (target != null && target.GetComponentInParent<InventorySlotUI>() != null && ui != null && ui.Box != null)
            ui.Box.ReturnToInventory(index);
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
