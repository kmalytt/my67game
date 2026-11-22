using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

// Висаджування предмета з plantPrefab (саджанця) на вільну клітинку трави/землі перед гравцем.
// Заборонено: вода, стежки, клітинки з колізією, будинок, інші дерева й саджанці.
public class SaplingPlanter : MonoBehaviour
{
    [SerializeField] Tilemap groundMap;
    [SerializeField] Tilemap collisionMap;
    [Tooltip("Тайли Ground, на яких садити не можна (вода, стежки)")]
    [SerializeField] TileBase[] forbiddenGroundTiles;
    [Tooltip("Відстань від гравця до клітинки посадки")]
    [SerializeField] float offsetDistance = 1f;
    [Tooltip("Мінімальна відстань до інших дерев і саджанців")]
    [SerializeField] float treeSpacing = 1.4f;
    [Tooltip("Куди складати посаджені дерева в ієрархії")]
    [SerializeField] Transform plantedParent;

    CharacterController2D character;
    Rigidbody2D body;
    HashSet<TileBase> forbidden;
    readonly List<Collider2D> hits = new List<Collider2D>();

    void Awake()
    {
        character = GetComponent<CharacterController2D>();
        body = GetComponent<Rigidbody2D>();
        forbidden = new HashSet<TileBase>(forbiddenGroundTiles ?? new TileBase[0]);
    }

    // true — предмет посаджено
    public bool TryPlant(ItemData item)
    {
        if (item == null || item.plantPrefab == null || groundMap == null) return false;

        Vector2 dir = character != null && character.lastMotionVector.sqrMagnitude > 0.01f ? character.lastMotionVector : Vector2.down;
        // Найближча з 4 сторін — щоб садити рівно по сітці
        dir = Mathf.Abs(dir.x) > Mathf.Abs(dir.y) ? new Vector2(Mathf.Sign(dir.x), 0f) : new Vector2(0f, Mathf.Sign(dir.y));
        Vector2 origin = body != null ? body.position : (Vector2)transform.position;
        Vector3Int cell = groundMap.WorldToCell(origin + dir * offsetDistance);

        string reason = CanPlant(cell);
        if (reason != null)
        {
            Debug.Log("Тут не можна посадити: " + reason);
            return false;
        }
        if (!InventoryManager.Instance.ConsumeSelected(1)) return false;

        Vector3 center = groundMap.GetCellCenterWorld(cell);
        Vector3 pos = new Vector3(center.x, center.y - 0.3125f, 0f);
        var go = Instantiate(item.plantPrefab, pos, Quaternion.identity, plantedParent);
        go.name = item.plantPrefab.name;
        Debug.Log($"Посаджено: {item.displayName} у клітинку {cell.x},{cell.y}.");
        return true;
    }

    string CanPlant(Vector3Int cell)
    {
        var ground = groundMap.GetTile(cell);
        if (ground == null) return "за межами карти";
        if (forbidden.Contains(ground)) return "вода або стежка";
        if (collisionMap != null && collisionMap.HasTile(cell)) return "перешкода";

        Vector2 center = groundMap.GetCellCenterWorld(cell);
        var filter = new ContactFilter2D();
        filter.useTriggers = true;
        filter.useLayerMask = false;

        // Тверді об'єкти на клітинці (будинок, скриня, ліхтарі, каміння, стовбури)
        int n = Physics2D.OverlapBox(center, new Vector2(0.9f, 0.9f), 0f, filter, hits);
        for (int i = 0; i < n; i++)
        {
            var c = hits[i];
            if (c == null || c.attachedRigidbody == body) continue;
            if (c.GetComponentInParent<GrowingTree>() != null) return "тут уже росте саджанець";
            if (!c.isTrigger && c.GetComponentInParent<CharacterController2D>() == null) return "місце зайняте";
        }

        // Не впритул до інших дерев і саджанців
        n = Physics2D.OverlapCircle(center, treeSpacing, filter, hits);
        for (int i = 0; i < n; i++)
        {
            var c = hits[i];
            if (c == null) continue;
            if (c.GetComponentInParent<TreeCottable>() != null || c.GetComponentInParent<GrowingTree>() != null) return "занадто близько до іншого дерева";
        }
        return null;
    }
}
