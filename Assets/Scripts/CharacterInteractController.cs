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
        Vector2 position = rgbd2d.position + characterController.lastMotionVector * offsetDistance;
        Collider2D[] colliders = Physics2D.OverlapCircleAll(position, sizeofInteractableArea);


            foreach (Collider2D c in colliders)
        {
            Interactable hit = c.GetComponent<Interactable>();
            if (hit != null)
            {
                highlightController.Highlight(hit.gameObject);
                return;
            }
        }

        highlightController.Hide();

    }

    // Повертає true, якщо відбулася взаємодія
    private bool Interact()
    {
        Vector2 position = rgbd2d.position + characterController.lastMotionVector * offsetDistance;
        Collider2D[] colliders = Physics2D.OverlapCircleAll(position, sizeofInteractableArea);

        foreach (Collider2D c in colliders)
        {
            Interactable hit = c.GetComponent<Interactable>();
            if (hit != null)
            {
                hit.Interact(character);
                return true;
            }
        }
        return false;
    }
}
