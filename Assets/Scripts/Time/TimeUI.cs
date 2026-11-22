using UnityEngine;
using UnityEngine.UI;

// Індикатор у кутку: «День 1 | 08:00» і фаза доби («Світанок», «День», «Захід сонця», «Ніч»)
public class TimeUI : MonoBehaviour
{
    [SerializeField] Text dayText;
    [Tooltip("Необов'язково: окремий текст для годинника (якщо порожньо — час показується в dayText)")]
    [SerializeField] Text timeText;
    [SerializeField] Text phaseText;
    [SerializeField] Color dawnPhaseColor = new Color(0.55f, 0.22f, 0.30f);
    [SerializeField] Color dayPhaseColor = new Color(0.50f, 0.24f, 0.02f);
    [SerializeField] Color sunsetPhaseColor = new Color(0.66f, 0.26f, 0.02f);
    [SerializeField] Color nightPhaseColor = new Color(0.12f, 0.20f, 0.50f);

    void Update()
    {
        var tm = TimeManager.Instance;
        if (tm == null) return;

        if (timeText != null)
        {
            dayText.text = "День " + tm.Day;
            timeText.text = tm.ClockText;
        }
        else
        {
            dayText.text = $"День {tm.Day} | {tm.ClockText}";
        }

        if (phaseText != null)
        {
            phaseText.text = tm.IsFastForward ? tm.PhaseName + " »" : tm.PhaseName;
            switch (tm.Phase)
            {
                case DayPhase.Dawn: phaseText.color = dawnPhaseColor; break;
                case DayPhase.Day: phaseText.color = dayPhaseColor; break;
                case DayPhase.Sunset: phaseText.color = sunsetPhaseColor; break;
                default: phaseText.color = nightPhaseColor; break;
            }
        }
    }
}
