using UnityEngine;

// Посаджений саджанець: стадії росту за ігровим часом (TimeManager),
// після hoursToGrow ігрових годин замінюється дорослим деревом (OakTree з TreeCottable).
[RequireComponent(typeof(SpriteRenderer))]
public class GrowingTree : MonoBehaviour
{
    [Tooltip("Спрайти стадій росту: паросток → молоде деревце")]
    [SerializeField] Sprite[] stages;
    [Tooltip("Префаб дорослого дерева")]
    [SerializeField] GameObject grownPrefab;
    [Tooltip("Скільки ігрових годин росте саджанець (48–72 = 2–3 ігрові дні)")]
    [SerializeField, Min(0.1f)] float hoursToGrow = 60f;

    [SerializeField, HideInInspector] float plantedAtHours = -1f;

    SpriteRenderer sr;
    int stage = -1;

    public float Progress
    {
        get
        {
            var tm = TimeManager.Instance;
            if (tm == null || plantedAtHours < 0f) return 0f;
            return Mathf.Clamp01((tm.TotalHours - plantedAtHours) / hoursToGrow);
        }
    }

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        if (plantedAtHours < 0f) Plant();
        UpdateStage();
    }

    public void Plant()
    {
        plantedAtHours = TimeManager.Instance != null ? TimeManager.Instance.TotalHours : 0f;
        stage = -1;
        UpdateStage();
    }

    void Update()
    {
        UpdateStage();
        if (Progress >= 1f && !PlayerInTheWay()) Grow();
    }

    void UpdateStage()
    {
        if (stages == null || stages.Length == 0 || sr == null) return;
        int s = Mathf.Min(stages.Length - 1, Mathf.FloorToInt(Progress * stages.Length));
        if (s == stage) return;
        stage = s;
        sr.sprite = stages[s];
    }

    // Не виростаємо, поки гравець стоїть на цій клітинці (щоб не застряг у стовбурі)
    bool PlayerInTheWay()
    {
        if (GameManager.instance == null || GameManager.instance.player == null) return false;
        var p = GameManager.instance.player.transform.position;
        return Mathf.Abs(p.x - transform.position.x) < 0.9f && Mathf.Abs(p.y - transform.position.y) < 0.9f;
    }

    void Grow()
    {
        if (grownPrefab != null)
        {
            var tree = Instantiate(grownPrefab, transform.position, Quaternion.identity, transform.parent);
            tree.name = grownPrefab.name + " (виросло)";
        }
        Destroy(gameObject);
    }
}
