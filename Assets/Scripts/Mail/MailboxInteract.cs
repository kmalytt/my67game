using UnityEngine;

// Поштова скринька: ЛКМ відкриває вікно пошти.
// Над скринькою підстрибує і світиться конверт, поки є непрочитані листи.
public class MailboxInteract : Interactable
{
    [SerializeField] Transform envelope;
    [SerializeField] float bobPixels = 2f;
    [SerializeField] float bobSpeed = 4f;
    [SerializeField] float pixelsPerUnit = 16f;

    Vector3 envelopeBase;

    void Start()
    {
        if (envelope != null) envelopeBase = envelope.localPosition;
    }

    void Update()
    {
        if (envelope == null) return;
        bool unread = MailManager.Instance != null && MailManager.Instance.UnreadCount > 0;
        if (envelope.gameObject.activeSelf != unread) envelope.gameObject.SetActive(unread);
        if (!unread) return;
        // Підстрибування з кроком у цілий піксель
        float y = Mathf.Round(Mathf.Abs(Mathf.Sin(Time.time * bobSpeed)) * bobPixels) / pixelsPerUnit;
        envelope.localPosition = envelopeBase + new Vector3(0f, y, 0f);
    }

    public override void Interact(Character character)
    {
        if (MailUI.Instance != null) MailUI.Instance.Open(transform);
    }
}
