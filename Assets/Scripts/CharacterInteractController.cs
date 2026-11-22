using UnityEngine;

// Обробка миші у світі:
//  • ПКМ — йти в точку (рух по кліку);
//  • ЛКМ по об'єкту (дерево, скринька, ящик, торговець) — підійти й використати / взаємодіяти;
//  • ЛКМ по вільній землі далеко — йти туди; поруч з гравцем — повернутися в той бік і
//    застосувати предмет з хотбару (сокира, саджанець) або взаємодіяти, як раніше.
public class CharacterInteractController : MonoBehaviour
{
    CharacterController2D characterController;
    Rigidbody2D rgbd2d;
    [SerializeField] float offsetDistance = 1f;
    [SerializeField] float sizeofInteractableArea = 1.2f;
    [Tooltip("Відстань, з якої можна діяти на об'єкт без підходу")]
    [SerializeField] float reach = 1.35f;
    [Tooltip("Клік по землі ближче за цю відстань — дія в бік кліку, далі — рух")]
    [SerializeField] float nearClickRadius = 1.75f;
    Character character;
    [SerializeField] HighlightController highlightController;
    [Tooltip("Писати в Console, куди і по чому клікнули (для налагодження)")]
    [SerializeField] bool debugClicks = false;
    ToolsCharacterController toolsCharacterController;
    Camera cam;

    private void Awake()
    {
        characterController = GetComponent<CharacterController2D>();
        rgbd2d = GetComponent<Rigidbody2D>();
        character = GetComponent<Character>();
        toolsCharacterController = GetComponent<ToolsCharacterController>();
    }

    private void Update()
    {
        Check();
        if (debugClicks && (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)))
            Debug.Log($"[Клік] кнопка {(Input.GetMouseButtonDown(0) ? "ЛКМ" : "ПКМ")}, пауза={PauseMenu.IsPaused}, рюкзак={InventoryUI.IsBackpackOpen}, вікно={GameWindow.AnyOpen}, надUI={(UnityEngine.EventSystems.EventSystem.current != null && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())}, світ={MouseWorld()}");
        if (PauseMenu.IsPaused || InventoryUI.BlocksWorldInput) return;

        if (Input.GetMouseButtonDown(1))
        {
            characterController.MoveTo(MouseWorld());
        }
        else if (Input.GetMouseButtonDown(0))
        {
            HandleLeftClick(MouseWorld());
        }
    }

    Vector2 MouseWorld()
    {
        if (cam == null) cam = Camera.main;
        return cam != null ? (Vector2)cam.ScreenToWorldPoint(Input.mousePosition) : rgbd2d.position;
    }

    void HandleLeftClick(Vector2 point)
    {
        Vector2 feet = rgbd2d.position;
        Component target = FindClickTarget(point);
        if (debugClicks) Debug.Log($"[Клік] ціль: {(target != null ? target.name + " (" + target.GetType().Name + ")" : "земля")}, відстань {Vector2.Distance(feet, point):0.0}");
        if (target != null)
        {
            Vector2 closest = ClosestPointOf(target, feet);
            if (Vector2.Distance(feet, closest) <= reach)
            {
                characterController.CancelAutoMove();
                ActOn(target);
            }
            else
            {
                characterController.MoveTo(closest, () =>
                {
                    if (target != null && Vector2.Distance(rgbd2d.position, ClosestPointOf(target, rgbd2d.position)) <= reach + 0.3f)
                        ActOn(target);
                });
            }
            return;
        }

        if (Vector2.Distance(feet, point) <= nearClickRadius)
        {
            characterController.CancelAutoMove();
            characterController.FaceTowards(point - feet);
            if (!Interact() && toolsCharacterController != null) toolsCharacterController.UseTool();
        }
        else
        {
            characterController.MoveTo(point);
        }
    }

    static Vector2 ClosestPointOf(Component target, Vector2 from)
    {
        var col = target.GetComponent<Collider2D>();
        return col != null ? col.ClosestPoint(from) : (Vector2)target.transform.position;
    }

    void ActOn(Component target)
    {
        if (target == null) return;
        characterController.FaceTowards((Vector2)target.transform.position - rgbd2d.position);
        if (target is Interactable interactable) interactable.Interact(character);
        else if (target is ToolHit hit && toolsCharacterController != null) toolsCharacterController.UseToolOn(hit);
    }

    // Об'єкт під курсором: спершу колайдер, потім спрайт (крона дерева, дах прилавка)
    Component FindClickTarget(Vector2 point)
    {
        foreach (var c in Physics2D.OverlapPointAll(point))
        {
            var t = TargetOf(c);
            if (t != null) return t;
        }
        Component best = null;
        float bestDistance = float.MaxValue;
        foreach (var c in Physics2D.OverlapCircleAll(point, 3.5f))
        {
            var t = TargetOf(c);
            if (t == null) continue;
            // Будь-який спрайт об'єкта (крона дерева, тент прилавка, сам Торговець)
            foreach (var sr in t.GetComponentsInChildren<SpriteRenderer>())
            {
                if (sr == null || !sr.enabled || sr.sprite == null) continue;
                if (!sr.bounds.Contains(new Vector3(point.x, point.y, sr.bounds.center.z))) continue;
                float d = Vector2.Distance(point, sr.bounds.center);
                if (d < bestDistance) { bestDistance = d; best = t; }
            }
        }
        return best;
    }

    Component TargetOf(Collider2D c)
    {
        if (c == null || c.attachedRigidbody == rgbd2d) return null;
        var i = c.GetComponentInParent<Interactable>();
        if (i != null) return i;
        return c.GetComponentInParent<ToolHit>();
    }

    private void Check()
    {
        Interactable hit = FindInteractable();
        if (hit != null)
        {
            highlightController.Highlight(hit.gameObject);
            return;
        }
        highlightController.Hide();
    }

    // Повертає true, якщо відбулася взаємодія
    private bool Interact()
    {
        Interactable hit = FindInteractable();
        if (hit == null) return false;
        hit.Interact(character);
        return true;
    }

    // Найближчий до точки перед гравцем об'єкт взаємодії (поштова скринька, ящик, торговець)
    Interactable FindInteractable()
    {
        Vector2 position = rgbd2d.position + characterController.lastMotionVector * offsetDistance;
        Collider2D[] colliders = Physics2D.OverlapCircleAll(position, sizeofInteractableArea);
        Interactable best = null;
        float bestDistance = float.MaxValue;
        foreach (Collider2D c in colliders)
        {
            Interactable hit = c.GetComponentInParent<Interactable>();
            if (hit == null) continue;
            float d = Vector2.Distance(c.ClosestPoint(position), position);
            if (d < bestDistance)
            {
                bestDistance = d;
                best = hit;
            }
        }
        return best;
    }
}
