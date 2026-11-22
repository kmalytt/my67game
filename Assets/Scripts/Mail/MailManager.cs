using System;
using System.Collections.Generic;
using UnityEngine;

// Отриманий лист і його статус
[Serializable]
public class MailEntry
{
    public MailData data;
    public bool read;
    public int dayReceived;
}

// Пошта гравця: сюжетні листи-підказки.
// Лист 1 — одразу на старті (День 1), Лист 2 — після першого продажу, Лист 3 — на початку Дня 3.
public class MailManager : MonoBehaviour
{
    public static MailManager Instance { get; private set; }

    [SerializeField] MailData welcomeLetter;
    [SerializeField] MailData firstSaleLetter;
    [SerializeField] MailData nightForestLetter;
    [SerializeField, Min(1)] int nightForestDay = 3;

    readonly List<MailEntry> inbox = new List<MailEntry>();

    public IReadOnlyList<MailEntry> Inbox => inbox;
    public event Action OnMailChanged;

    public int UnreadCount
    {
        get
        {
            int n = 0;
            foreach (var e in inbox) if (!e.read) n++;
            return n;
        }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        Deliver(welcomeLetter);
    }

    void Update()
    {
        var tm = TimeManager.Instance;
        if (tm != null && tm.Day >= nightForestDay) Deliver(nightForestLetter);
    }

    // Викликає Ящик для продажу після продажу
    public void OnItemsSold()
    {
        Deliver(firstSaleLetter);
    }

    public bool HasLetter(MailData mail)
    {
        foreach (var e in inbox) if (e.data == mail) return true;
        return false;
    }

    public bool Deliver(MailData mail, bool notify = true)
    {
        if (mail == null || HasLetter(mail)) return false;
        int day = TimeManager.Instance != null ? TimeManager.Instance.Day : 1;
        inbox.Insert(0, new MailEntry { data = mail, read = false, dayReceived = day });
        OnMailChanged?.Invoke();
        if (notify) UIToast.Show($"Нова пошта: «{mail.title}». Загляньте в поштову скриньку біля будинку.", 3.5f);
        return true;
    }

    public void MarkRead(MailEntry entry)
    {
        if (entry == null || entry.read) return;
        entry.read = true;
        OnMailChanged?.Invoke();
    }
}
