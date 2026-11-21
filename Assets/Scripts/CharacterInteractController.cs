using UnityEngine;

public class CharacterInteractController : MonoBehaviour
{
    CharacterController2D characterController;
    Rigidbody2D rgbd2d;
    [SerializeField] float offsetDistance = 1f;
    [SerializeField] float sizeofInteractableArea = 1.2f;
    Character character;
    [SerializeField] HighlightController highlightController;
    ToolsCharacterController toolsCharacterController;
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

        // Єдина точка обробки ЛКМ: спершу взаємодія (NPC, скриня),
        // і лише якщо поруч немає Interactable — використання інструмента.
        // Клік по UI або відкритий рюкзак не впливає на ігровий світ
        if (Input.GetMouseButtonDown(0) && !InventoryUI.BlocksWorldInput)
        {
            if (!Interact() && toolsCharacterController != null)
            {
                toolsCharacterController.UseTool();
            }
        }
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

    // Найближчий до точки перед гравцем об'єкт взаємодії (скриня, поштова скринька, ящик, торговець)
    Interactable FindInteractable()
    {
        Vector2 position = rgbd2d.position + characterController.lastMotionVector * offsetDistance;
        Collider2D[] colliders = Physics2D.OverlapCircleAll(position, sizeofInteractableArea);
        Interactable best = null;
        float bestDistance = float.MaxValue;
        foreach (Collider2D c in colliders)
        {
            Interactable hit = c.GetComponent<Interactable>();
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
