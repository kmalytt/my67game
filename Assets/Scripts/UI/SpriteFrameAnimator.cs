using UnityEngine;

// Проста покадрова анімація спрайта (наприклад, Торговець, що стоїть за прилавком)
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteFrameAnimator : MonoBehaviour
{
    [SerializeField] Sprite[] frames;
    [SerializeField, Min(0.02f)] float frameTime = 0.26f;

    SpriteRenderer sr;
    float t;
    int index;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (frames == null || frames.Length < 2) return;
        t += Time.deltaTime;
        if (t < frameTime) return;
        t -= frameTime;
        index = (index + 1) % frames.Length;
        sr.sprite = frames[index];
    }
}
