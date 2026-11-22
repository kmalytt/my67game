using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Хотбар (завжди видно) + рюкзак (Tab / I), рамка активного слота, перетягування предметів
public class InventoryUI : MonoBehaviour
{
    public static bool IsBackpackOpen { get; private set; }
    public static bool IsDragging { get; private set; }

    // true, якщо клік мишею має йти в UI, а не в ігровий світ
    public static bool BlocksWorldInput =>
        IsBackpackOpen || IsDragging || GameWindow.AnyOpen || PauseMenu.IsPaused ||
        (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject());

    [SerializeField] GameObject backpackPanel;
    [SerializeField] RectTransform hotbarSelectFrame;
    [SerializeField] Image dragIcon;
    [SerializeField] Text dragCount;
    [SerializeField] Sprite slotNormal;
    [SerializeField] Sprite slotHover;
    [SerializeField] InventorySlotUI[] slotViews;

    public static InventoryUI Instance { get; private set; }

    InventoryManager inv;
    int dragFrom = -1;
    bool externalDrag;

    // Слот інвентаря, з якого зараз тягнуть предмет (-1 — нічого)
    public int DragFromIndex => dragFrom;

    void Awake()
    {
        Instance = this;
    }

    public Sprite SlotNormal => slotNormal;
    public Sprite SlotHover => slotHover;

    void Start()
    {
        inv = InventoryManager.Instance;
        if (inv == null)
        {
            Debug.LogError("InventoryUI: на сцені немає InventoryManager.", this);
            enabled = false;
            return;
        }
        foreach (var v in slotViews) v.Init(this);
        inv.OnInventoryChanged += Refresh;
        inv.OnSelectedHotbarChanged += OnSelected;
        dragIcon.gameObject.SetActive(false);
        SetBackpack(false);
        Refresh();
        OnSelected(inv.SelectedHotbarIndex);
    }

    void OnDestroy()
    {
        if (inv != null)
        {
            inv.OnInventoryChanged -= Refresh;
            inv.OnSelectedHotbarChanged -= OnSelected;
        }
        IsBackpackOpen = false;
        IsDragging = false;
        if (Instance == this) Instance = null;
    }

    // Іконка під курсором для перетягування з інших вікон (Ящик для продажу)
    public void ShowExternalDrag(Sprite sprite, int count)
    {
        externalDrag = true;
        dragIcon.sprite = sprite;
        FitIcon(dragIcon, sprite);
        dragCount.text = count > 1 ? count.ToString() : "";
        dragIcon.gameObject.SetActive(true);
        dragIcon.transform.SetAsLastSibling();
        dragIcon.rectTransform.position = Input.mousePosition;
    }

    public void HideExternalDrag()
    {
        externalDrag = false;
        if (!IsDragging && dragIcon != null) dragIcon.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!PauseMenu.IsPaused && (Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(KeyCode.I))) SetBackpack(!IsBackpackOpen);
        if (IsDragging || externalDrag) dragIcon.rectTransform.position = Input.mousePosition;
    }

    public void SetBackpack(bool open)
    {
        IsBackpackOpen = open;
        backpackPanel.SetActive(open);
        if (!open) EndDrag();
    }

    public void Refresh()
    {
        foreach (var v in slotViews) v.Show(inv.GetSlot(v.Index));
    }

    void OnSelected(int index)
    {
        foreach (var v in slotViews)
        {
            if (v.Index != index) continue;
            hotbarSelectFrame.SetParent(v.transform, false);
            hotbarSelectFrame.anchoredPosition = Vector2.zero;
            hotbarSelectFrame.SetAsLastSibling();
            break;
        }
    }

    // Іконка в слоті: збереження пропорцій і цілочисельний масштаб (піксель-арт не розтягується).
    // 16px-іконки показуються 1:1, 32–34px — рівно вдвічі менше.
    public const float MaxIconSize = 18f;

    public static void FitIcon(Image img, Sprite sprite)
    {
        if (img == null || sprite == null) return;
        img.preserveAspect = true;
        Vector2 size = sprite.rect.size;
        float k = 1f;
        while (Mathf.Max(size.x, size.y) * k > MaxIconSize) k *= 0.5f;
        img.rectTransform.sizeDelta = size * k;
    }

    public void BeginDrag(int index)
    {
        var slot = inv.GetSlot(index);
        if (slot.IsEmpty) return;
        dragFrom = index;
        IsDragging = true;
        dragIcon.sprite = slot.item.icon;
        FitIcon(dragIcon, slot.item.icon);
        dragCount.text = slot.count > 1 ? slot.count.ToString() : "";
        dragIcon.gameObject.SetActive(true);
        dragIcon.transform.SetAsLastSibling();
        dragIcon.rectTransform.position = Input.mousePosition;
    }

    public void DropOn(int index)
    {
        if (!IsDragging || dragFrom < 0) return;
        inv.MoveOrMerge(dragFrom, index);
        EndDrag();
    }

    public void EndDrag()
    {
        dragFrom = -1;
        IsDragging = false;
        if (dragIcon != null) dragIcon.gameObject.SetActive(false);
    }
}
