using UnityEngine;
using UnityEngine.UI;

// Індикатор Золотих монет на HUD (біля годинника)
public class CurrencyHUD : MonoBehaviour
{
    [SerializeField] Text goldText;
    [SerializeField] RectTransform coinIcon;
    [Tooltip("Колір числа на короткий час після отримання золота")]
    [SerializeField] Color gainColor = new Color(0.20f, 0.45f, 0.05f);

    int shown = int.MinValue;
    Color baseColor;
    float flash;
    Vector2 coinBase;

    void Start()
    {
        if (goldText != null) baseColor = goldText.color;
        if (coinIcon != null) coinBase = coinIcon.anchoredPosition;
    }

    void Update()
    {
        var cm = CurrencyManager.Instance;
        int gold = cm != null ? cm.Gold : 0;
        if (gold != shown)
        {
            if (shown != int.MinValue && gold > shown) flash = 0.8f;
            shown = gold;
            goldText.text = gold.ToString();
        }

        if (flash > 0f)
        {
            flash -= Time.unscaledDeltaTime;
            goldText.color = flash > 0f ? gainColor : baseColor;
            if (coinIcon != null) coinIcon.anchoredPosition = coinBase + new Vector2(0f, flash > 0.4f ? 1f : 0f);
        }
    }
}
