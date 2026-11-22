using UnityEngine;
using UnityEngine.UI;

// Іконка листа на HUD з лічильником непрочитаних: світиться й підстрибує, коли є нова пошта
public class MailHUD : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] GameObject badge;
    [SerializeField] Text badgeText;
    [SerializeField] Color glowColor = new Color(1f, 0.85f, 0.35f);
    [SerializeField, Range(0f, 1f)] float idleAlpha = 0.4f;

    Vector2 iconBase;

    void Start()
    {
        if (icon != null) iconBase = icon.rectTransform.anchoredPosition;
    }

    void Update()
    {
        int n = MailManager.Instance != null ? MailManager.Instance.UnreadCount : 0;
        bool has = n > 0;
        if (badge != null && badge.activeSelf != has) badge.SetActive(has);
        if (badgeText != null) badgeText.text = n.ToString();
        if (icon == null) return;

        if (has)
        {
            float t = Mathf.PingPong(Time.unscaledTime * 1.6f, 1f);
            icon.color = Color.Lerp(Color.white, glowColor, t);
            icon.rectTransform.anchoredPosition = iconBase + new Vector2(0f, t > 0.5f ? 1f : 0f);
        }
        else
        {
            icon.color = new Color(1f, 1f, 1f, idleAlpha);
            icon.rectTransform.anchoredPosition = iconBase;
        }
    }
}
