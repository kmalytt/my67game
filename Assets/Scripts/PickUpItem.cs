using UnityEngine;

public class PickUpItem : MonoBehaviour
{
    Transform player;
    [SerializeField] float speed = 5f;
    [SerializeField] float pickUpDistance = 1.5f;
    [SerializeField] float ttl = 10f;
    bool warnedNoPlayer;

    [Header("Інвентар")]
    [SerializeField] ItemData item;
    [SerializeField, Min(1)] int count = 1;

    private void Start()
    {
        TryFindPlayer();
    }

    private void Update()
    {
        // Відлік часу життя предмета
        ttl -= Time.deltaTime;
        if (ttl < 0)
        {
            Destroy(gameObject);
            return;
        }

        if (player == null && !TryFindPlayer())
        {
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance > pickUpDistance)
        {
            return;
        }

        // Інвентар заповнений — не притягуємо предмет
        if (item != null && InventoryManager.Instance != null && !HasSpace())
        {
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            player.position,
            speed * Time.deltaTime
            );

        if (distance < 0.1f)
        {
            // Складаємо в інвентар (у стаки до 50); якщо місця немає — предмет лишається на землі
            if (item == null || InventoryManager.Instance == null)
            {
                Destroy(gameObject);
                return;
            }
            count = InventoryManager.Instance.AddItem(item, count);
            if (count <= 0)
            {
                Destroy(gameObject);
            }
        }
    }

    // Безпечний пошук гравця через GameManager (без NullReferenceException)
    bool TryFindPlayer()
    {
        if (GameManager.instance == null || GameManager.instance.player == null)
        {
            if (!warnedNoPlayer)
            {
                Debug.LogWarning("PickUpItem: GameManager або GameManager.player не знайдено на сцені.", this);
                warnedNoPlayer = true;
            }
            return false;
        }

        player = GameManager.instance.player.transform;
        return true;
    }

    bool HasSpace()
    {
        var inv = InventoryManager.Instance;
        for (int i = 0; i < InventoryManager.TotalSlots; i++)
        {
            var s = inv.GetSlot(i);
            if (s.IsEmpty || (s.item == item && s.count < item.MaxStack)) return true;
        }
        return false;
    }
}
