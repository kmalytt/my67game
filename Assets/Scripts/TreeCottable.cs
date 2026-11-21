using UnityEngine;

public class TreeCottable : ToolHit
{

    [SerializeField] GameObject pickUpDrop;
    [SerializeField] int dropCount = 5;
    [SerializeField] float spread = 0.7f;

    // Дерево рубається лише сокирою
    public override ToolType RequiredTool => ToolType.Axe;

    public override void Hit()
    {
        Destroy(gameObject);

        while (dropCount > 0)
        {
            dropCount -= 1;

            Vector3 position = transform.position;
            position.x += spread* UnityEngine.Random.value - spread / 2;
            position.y += spread *UnityEngine.Random.value - spread / 2;
            GameObject go=Instantiate(pickUpDrop);
            go.transform.position =position;
        }
     }
}
