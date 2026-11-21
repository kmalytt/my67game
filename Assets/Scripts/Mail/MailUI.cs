using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Вікно пошти: список листів зліва, текст обраного листа справа
public class MailUI : GameWindow
{
    public static MailUI Instance { get; private set; }

    [SerializeField] RectTransform listContent;
    [SerializeField] Button itemTemplate;
    [SerializeField] Text titleText;
    [SerializeField] Text senderText;
    [SerializeField] Text bodyText;
    [SerializeField] Button closeButton;
    [SerializeField] Sprite itemNormal;
    [SerializeField] Sprite itemSelected;
    [SerializeField] Color unreadColor = new Color(0.55f, 0.18f, 0.02f);
    [SerializeField] Color readColor = new Color(0.23f, 0.12f, 0.05f);

    readonly List<Button> items = new List<Button>();
    MailEntry selected;

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        if (itemTemplate != null) itemTemplate.gameObject.SetActive(false);
        if (closeButton != null) closeButton.onClick.AddListener(Close);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (Instance == this) Instance = null;
    }

    public void Open(Transform near)
    {
        Show(near);
        var mm = MailManager.Instance;
        selected = null;
        if (mm != null)
        {
            // Спершу показуємо найновіший непрочитаний лист
            foreach (var e in mm.Inbox) if (!e.read) { selected = e; break; }
            if (selected == null && mm.Inbox.Count > 0) selected = mm.Inbox[0];
        }
        Select(selected);
    }

    void Select(MailEntry entry)
    {
        selected = entry;
        if (entry != null && MailManager.Instance != null) MailManager.Instance.MarkRead(entry);
        if (entry == null)
        {
            titleText.text = "Пошта порожня";
            senderText.text = "";
            bodyText.text = "Нових листів поки немає.";
        }
        else
        {
            titleText.text = entry.data.title;
            senderText.text = $"Від: {entry.data.sender}   ·   День {entry.dayReceived}";
            bodyText.text = entry.data.body;
        }
        Rebuild();
    }

    void Rebuild()
    {
        foreach (var b in items) if (b != null) Destroy(b.gameObject);
        items.Clear();
        var mm = MailManager.Instance;
        if (mm == null || itemTemplate == null) return;
        foreach (var e in mm.Inbox)
        {
            var entry = e;
            var b = Instantiate(itemTemplate, listContent);
            b.gameObject.SetActive(true);
            b.name = "Mail_" + entry.data.id;
            var label = b.GetComponentInChildren<Text>();
            if (label != null)
            {
                label.text = (entry.read ? "" : "• ") + entry.data.title;
                label.fontStyle = entry.read ? FontStyle.Normal : FontStyle.Bold;
                label.color = entry.read ? readColor : unreadColor;
            }
            var img = b.GetComponent<Image>();
            if (img != null) img.sprite = entry == selected ? itemSelected : itemNormal;
            b.onClick.AddListener(() => Select(entry));
            items.Add(b);
        }
    }
}
