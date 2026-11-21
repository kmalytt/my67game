using UnityEngine;

public class HighlightController : MonoBehaviour
{
    [SerializeField] GameObject highlighter;
    [SerializeField] Vector3 offset; // Додаткове зміщення маркеру (налаштовується в Inspector)
    [SerializeField] float gapAboveTarget = 0.125f; // Відступ над верхнім краєм об'єкта (2 px при 16 PPU)
    [SerializeField] float pixelsPerUnit = 16f; // Для прив'язки маркера до піксельної сітки
    GameObject currentTarget;
    Renderer highlighterRenderer;

    private void Awake()
    {
        if (highlighter != null)
        {
            highlighterRenderer = highlighter.GetComponent<Renderer>();
        }
    }

    public void Highlight(GameObject target)
    {
        if (currentTarget == target)
        {
            return;
        }
        currentTarget = target;
        Highlight(GetTopCenter(target) + offset);
    }

    // anchor — верхня центральна точка об'єкта; маркер ставиться рівно по центру над нею
    public void Highlight(Vector3 anchor)
    {
        highlighter.SetActive(true);
        highlighter.transform.position = anchor;

        if (highlighterRenderer != null)
        {
            Bounds marker = highlighterRenderer.bounds;
            Vector3 shift = new Vector3(
                anchor.x - marker.center.x,
                anchor.y + gapAboveTarget - marker.min.y,
                0f);
            highlighter.transform.position = Snap(anchor + shift);
        }
    }

    public void Hide()
    {
        currentTarget = null;
        highlighter.SetActive(false);
    }

    // Верх-центр усіх видимих спрайтів об'єкта (враховує дочірні, напр. скриню)
    Vector3 GetTopCenter(GameObject target)
    {
        bool found = false;
        Bounds bounds = default;
        foreach (SpriteRenderer sr in target.GetComponentsInChildren<SpriteRenderer>())
        {
            if (!sr.enabled || sr.sprite == null) continue;
            if (highlighter != null && sr.transform.IsChildOf(highlighter.transform)) continue;
            if (!found) { bounds = sr.bounds; found = true; }
            else bounds.Encapsulate(sr.bounds);
        }

        if (!found)
        {
            return target.transform.position;
        }
        return new Vector3(bounds.center.x, bounds.max.y, target.transform.position.z);
    }

    Vector3 Snap(Vector3 p)
    {
        if (pixelsPerUnit <= 0f) return p;
        return new Vector3(
            Mathf.Round(p.x * pixelsPerUnit) / pixelsPerUnit,
            Mathf.Round(p.y * pixelsPerUnit) / pixelsPerUnit,
            p.z);
    }
}
