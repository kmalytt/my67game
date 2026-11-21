using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Ігрова доба = 27 хв: день 06:00–21:00 (1200 с), ніч 21:00–06:00 (420 с)
public class TimeManager : MonoBehaviour
{
    public const float DayStartHour = 6f;
    public const float NightStartHour = 21f;

    public static TimeManager Instance { get; private set; }

    [Header("Тривалість (реальні секунди)")]
    [SerializeField] float dayDuration = 1200f;
    [SerializeField] float nightDuration = 420f;
    [SerializeField, Range(0f, 23.99f)] float startHour = 8f;
    [Tooltip("Множник швидкості часу для тестів (1 = нормально)")]
    [SerializeField, Min(0f)] float timeScale = 1f;

    [Header("Global Light 2D")]
    [SerializeField] Light2D globalLight;
    [SerializeField] Color nightColor = new Color(0.30f, 0.36f, 0.62f);
    [SerializeField] float nightIntensity = 0.32f;
    [SerializeField] Color dawnColor = new Color(1f, 0.76f, 0.60f);
    [SerializeField] float dawnIntensity = 0.75f;
    [SerializeField] Color dayColor = Color.white;
    [SerializeField] float dayIntensity = 1f;
    [SerializeField] Color sunsetColor = new Color(1f, 0.60f, 0.40f);
    [SerializeField] float sunsetIntensity = 0.8f;

    float cycleTime;
    bool lastNight;

    public int Day { get; private set; } = 1;
    public float Hour { get; private set; }
    public bool IsNight => Hour >= NightStartHour || Hour < DayStartHour;
    public float CycleLength => dayDuration + nightDuration;
    public string ClockText
    {
        get
        {
            int h = Mathf.FloorToInt(Hour);
            int m = Mathf.FloorToInt((Hour - h) * 60f);
            return $"{h:00}:{m:00}";
        }
    }

    public event Action<bool> OnNightChanged;
    public event Action<int> OnNewDay;

    void Awake()
    {
        Instance = this;
        cycleTime = HourToCycle(startHour);
        Hour = CycleToHour(cycleTime);
        lastNight = IsNight;
        ApplyLight();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        cycleTime += Time.deltaTime * timeScale;
        while (cycleTime >= CycleLength)
        {
            cycleTime -= CycleLength;
            Day++;
            OnNewDay?.Invoke(Day);
        }
        Hour = CycleToHour(cycleTime);
        if (IsNight != lastNight)
        {
            lastNight = IsNight;
            OnNightChanged?.Invoke(lastNight);
        }
        ApplyLight();
    }

    // cycleTime = секунди від 06:00
    float CycleToHour(float t)
    {
        if (t < dayDuration) return DayStartHour + 15f * t / dayDuration;
        return (NightStartHour + 9f * (t - dayDuration) / nightDuration) % 24f;
    }

    float HourToCycle(float h)
    {
        float d = (h - DayStartHour + 24f) % 24f;
        return d < 15f ? d / 15f * dayDuration : dayDuration + (d - 15f) / 9f * nightDuration;
    }

    void ApplyLight()
    {
        if (globalLight == null) return;
        Evaluate(Hour, out Color c, out float i);
        globalLight.color = c;
        globalLight.intensity = i;
    }

    // Світанок 06:00–07:30, день 07:30–19:30, захід 19:30–21:00, ніч 21:00–06:00
    void Evaluate(float h, out Color color, out float intensity)
    {
        if (h >= 6f && h < 6.75f) Lerp(nightColor, nightIntensity, dawnColor, dawnIntensity, (h - 6f) / 0.75f, out color, out intensity);
        else if (h >= 6.75f && h < 7.5f) Lerp(dawnColor, dawnIntensity, dayColor, dayIntensity, (h - 6.75f) / 0.75f, out color, out intensity);
        else if (h >= 7.5f && h < 19.5f) { color = dayColor; intensity = dayIntensity; }
        else if (h >= 19.5f && h < 20.25f) Lerp(dayColor, dayIntensity, sunsetColor, sunsetIntensity, (h - 19.5f) / 0.75f, out color, out intensity);
        else if (h >= 20.25f && h < 21f) Lerp(sunsetColor, sunsetIntensity, nightColor, nightIntensity, (h - 20.25f) / 0.75f, out color, out intensity);
        else { color = nightColor; intensity = nightIntensity; }
    }

    static void Lerp(Color a, float ia, Color b, float ib, float t, out Color c, out float i)
    {
        t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
        c = Color.Lerp(a, b, t);
        i = Mathf.Lerp(ia, ib, t);
    }
}
