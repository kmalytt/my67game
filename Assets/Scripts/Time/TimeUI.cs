using UnityEngine;
using UnityEngine.UI;

// Індикатор у кутку: «День 1», «08:30», фаза «День» / «Ніч»
public class TimeUI : MonoBehaviour
{
    [SerializeField] Text dayText;
    [SerializeField] Text timeText;
    [SerializeField] Text phaseText;
    [SerializeField] Color dayPhaseColor = new Color(0.50f, 0.24f, 0.02f);
    [SerializeField] Color nightPhaseColor = new Color(0.12f, 0.20f, 0.50f);

    void Update()
    {
        var tm = TimeManager.Instance;
        if (tm == null) return;
        dayText.text = "День " + tm.Day;
        timeText.text = tm.ClockText;
        phaseText.text = tm.IsNight ? "Ніч" : "День";
        phaseText.color = tm.IsNight ? nightPhaseColor : dayPhaseColor;
    }
}
