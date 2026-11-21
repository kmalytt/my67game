using UnityEngine;

public class PickUpItem : MonoBehaviour
{
    Transform player;
    [SerializeField] float speed = 5f;
    [SerializeField] float pickUpDistance = 1.5f;
    [SerializeField] float ttl = 10f;
    bool warnedNoPlayer;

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

        transform.position = Vector3.MoveTowards(
            transform.position,
            player.position,
            speed * Time.deltaTime
            );

        if (distance < 0.1f)
        {
            Destroy(gameObject);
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
}
