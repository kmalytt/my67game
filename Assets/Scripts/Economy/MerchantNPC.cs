using UnityEngine;

// Торговець: анімація спокою в 4 напрямках; повертається обличчям до гравця, коли той поруч
[RequireComponent(typeof(SpriteRenderer))]
public class MerchantNPC : MonoBehaviour
{
    [SerializeField] Sprite[] idleDown;
    [SerializeField] Sprite[] idleUp;
    [Tooltip("Кадри «праворуч»; ліворуч — дзеркально")]
    [SerializeField] Sprite[] idleRight;
    [SerializeField, Min(0.05f)] float frameTime = 0.26f;
    [SerializeField] float lookDistance = 4f;

    SpriteRenderer sr;
    float t;
    int frame;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Sprite[] set = idleDown;
        bool flip = false;
        var gm = GameManager.instance;
        if (gm != null && gm.player != null)
        {
            Vector2 d = gm.player.transform.position - transform.position;
            if (d.magnitude < lookDistance)
            {
                if (Mathf.Abs(d.x) > Mathf.Abs(d.y)) { set = idleRight; flip = d.x < 0f; }
                else set = d.y > 0f ? idleUp : idleDown;
            }
        }
        if (set == null || set.Length == 0) return;

        t += Time.deltaTime;
        if (t >= frameTime) { t -= frameTime; frame++; }
        sr.sprite = set[frame % set.Length];
        sr.flipX = flip;
    }
}
