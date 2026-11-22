using UnityEngine;

public class ToolsCharacterController : MonoBehaviour
{
    CharacterController2D character;
    Rigidbody2D rgbd2d;
    SaplingPlanter planter;
    [SerializeField] float offsetDistance = 1f;
    [SerializeField] float sizeofInteractableArea = 1.2f;
    private void Awake()
    {
        character = GetComponent<CharacterController2D>();
        rgbd2d = GetComponent<Rigidbody2D>();
        planter = GetComponent<SaplingPlanter>();
    }

    // ЛКМ обробляє CharacterInteractController:
    // інструмент спрацьовує лише тоді, коли поруч немає об'єкта для взаємодії.
    public bool UseTool()
    {
        // Предмет для посадки в активному слоті (саджанець) — садимо на клітинку перед гравцем
        var selected = InventoryManager.Instance != null ? InventoryManager.Instance.SelectedItem : null;
        if (selected != null && selected.plantPrefab != null)
        {
            return planter != null && planter.TryPlant(selected);
        }

        Vector2 position = rgbd2d.position + character.lastMotionVector * offsetDistance;
        Collider2D[] colliders = Physics2D.OverlapCircleAll(position, sizeofInteractableArea);

        foreach (Collider2D c in colliders)
        {
            ToolHit hit = c.GetComponent<ToolHit>();
            if (hit == null) continue;
            return UseToolOn(hit);
        }
        return false;
    }

    // Використати інструмент з активного слоту на конкретному об'єкті (клік мишкою по дереву)
    public bool UseToolOn(ToolHit hit)
    {
        if (hit == null) return false;
        // Потрібний інструмент має лежати в активному слоті хотбару
        ToolType required = hit.RequiredTool;
        if (required != ToolType.None)
        {
            var inventory = InventoryManager.Instance;
            if (inventory == null || !inventory.HasToolSelected(required))
            {
                UIToast.Show(required == ToolType.Axe
                    ? "Щоб рубати дерева, виберіть сокиру в хотбарі (1–7)."
                    : $"Потрібен інструмент: {required}. Виберіть його в хотбарі (1–7).");
                return false;
            }
        }
        hit.Hit();
        return true;
    }

}
