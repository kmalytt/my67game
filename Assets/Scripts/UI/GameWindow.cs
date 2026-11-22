using System.Collections.Generic;
using UnityEngine;

// Базове вікно гри (пошта, ящик продажу, крамниця).
// Відкрите вікно блокує кліки по ігровому світу; Esc або відхід від об'єкта закриває його.
public class GameWindow : MonoBehaviour
{
    static readonly List<GameWindow> openWindows = new List<GameWindow>();
    public static bool AnyOpen => openWindows.Count > 0;
    // Кадр, у якому вікно закрили клавішею Esc (щоб та сама Esc не відкрила паузу)
    public static int LastEscapeCloseFrame { get; private set; } = -1;

    public static void CloseAll()
    {
        foreach (var w in openWindows.ToArray()) w.Close();
    }

    [SerializeField] protected GameObject panel;
    [Tooltip("Вікно закривається, якщо гравець відійшов від об'єкта далі за цю відстань")]
    [SerializeField] float autoCloseDistance = 3f;

    Transform source;

    public bool IsOpen => panel != null && panel.activeSelf;

    protected virtual void Awake()
    {
        if (panel != null) panel.SetActive(false);
    }

    protected virtual void OnDestroy()
    {
        openWindows.Remove(this);
    }

    protected void Show(Transform near)
    {
        foreach (var w in openWindows.ToArray())
            if (w != this) w.Close();
        source = near;
        panel.SetActive(true);
        transform.SetAsLastSibling();
        if (!openWindows.Contains(this)) openWindows.Add(this);
    }

    public void Close()
    {
        if (!IsOpen) return;
        panel.SetActive(false);
        openWindows.Remove(this);
        source = null;
        OnClosed();
    }

    protected virtual void OnClosed() { }

    protected virtual void Update()
    {
        if (!IsOpen) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            LastEscapeCloseFrame = Time.frameCount;
            Close();
            return;
        }
        var gm = GameManager.instance;
        if (source != null && gm != null && gm.player != null &&
            Vector2.Distance(source.position, gm.player.transform.position) > autoCloseDistance)
        {
            Close();
        }
    }
}
