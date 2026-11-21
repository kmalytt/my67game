using UnityEngine;

public class TreeCottable : ToolHit
{

    [SerializeField] GameObject pickUpDrop;
    [SerializeField] int dropCount = 5;
    [SerializeField] float spread = 0.7f;

    [Header("Саджанець")]
    [Tooltip("Префаб саджанця, що може випасти при рубці")]
    [SerializeField] GameObject saplingDrop;
    [Tooltip("Шанс випадіння саджанця (0.4 = 40%)")]
    [SerializeField, Range(0f, 1f)] float saplingChance = 0.4f;

    // Дерево рубається лише сокирою
    public override ToolType RequiredTool => ToolType.Axe;

    public override void Hit()
    {
        Destroy(gameObject);

        while (dropCount > 0)
        {
            dropCount -= 1;
            Drop(pickUpDrop);
        }

        if (saplingDrop != null && Random.value < saplingChance)
        {
            Drop(saplingDrop);
        }
    }

    void Drop(GameObject prefab)
    {
        if (prefab == null) return;
        Vector3 position = transform.position;
        position.x += spread * Random.value - spread / 2;
        position.y += spread * Random.value - spread / 2;
        GameObject go = Instantiate(prefab);
        go.transform.position = position;
    }
}
