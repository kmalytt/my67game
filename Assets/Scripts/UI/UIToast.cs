using UnityEngine;
using UnityEngine.UI;

// Коротке повідомлення вгорі екрана («Продано на 50 золота», «Крамниця зачинена» тощо)
public class UIToast : MonoBehaviour
{
    public static UIToast Instance { get; private set; }

    [SerializeField] CanvasGroup group;
    [SerializeField] Text text;

    float timer;

    void Awake()
    {
        Instance = this;
        if (group != null) group.alpha = 0f;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public static void Show(string message, float seconds = 2.5f)
    {
        Debug.Log("[Гра] " + message);
        if (Instance == null || Instance.text == null) return;
        Instance.text.text = message;
        Instance.timer = seconds;
        Instance.group.alpha = 1f;
        Instance.transform.SetAsLastSibling();
    }

    void Update()
    {
        if (timer <= 0f) return;
        timer -= Time.unscaledDeltaTime;
        group.alpha = timer < 0.4f ? Mathf.Clamp01(timer / 0.4f) : 1f;
    }
}
