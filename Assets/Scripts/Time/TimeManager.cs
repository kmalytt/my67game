using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public enum DayPhase { Night, Dawn, Day, Sunset }

// Повна доба 24 години: 1 ігрова година = 1 хвилина реального часу (доба = 24 хв).
// Світанок 05:00–07:00, день 07:00–18:00, захід 18:00–20:30, ніч 20:30–05:00.
// Тест: утримуйте T — час іде в 60 разів швидше (Shift+T — у 600 разів).
public class TimeManager : MonoBehaviour
{
    public const float DawnStartHour = 5f;
    public const float DayStartHour = 7f;
    public const float SunsetStartHour = 18f;
    public const float NightStartHour = 20.5f;

    public static TimeManager Instance { get; private set; }

    [Header("Тривалість")]
    [Tooltip("Скільки реальних секунд триває 1 ігрова година")]
    [SerializeField, Min(0.01f)] float secondsPerHour = 60f;
    [SerializeField, Range(0f, 23.99f)] float startHour = 8f;
    [Tooltip("Загальний множник швидкості часу (1 = нормально)")]
    [SerializeField, Min(0f)] float timeScale = 1f;

    [Header("Тестова перемотка (Play Mode)")]
    [SerializeField] bool debugKeys = true;
    [SerializeField] KeyCode fastForwardKey = KeyCode.T;
    [SerializeField, Min(1f)] float fastForwardMultiplier = 60f;
    [SerializeField, Min(1f)] float fastForwardShiftMultiplier = 600f;

    [Header("Global Light 2D")]
    [SerializeField] Light2D globalLight;
    [SerializeField] Color nightColor = new Color(0.26f, 0.32f, 0.62f);
    [SerializeField] float nightIntensity = 0.30f;
    [SerializeField] Color dawnColor = new Color(1f, 0.78f, 0.66f);
    [SerializeField] float dawnIntensity = 0.72f;
    [SerializeField] Color dayColor = Color.white;
    [SerializeField] float dayIntensity = 1f;
    [SerializeField] Color sunsetColor = new Color(1f, 0.62f, 0.32f);
    [SerializeField] float sunsetIntensity = 0.82f;

    float hour;
    bool lastNight;

    public int Day { get; private set; } = 1;
    public float Hour => hour;
    // Ігрові години від початку гри (для росту рослин тощо)
    public float TotalHours => (Day - 1) * 24f + hour;
    public bool IsFastForward { get; private set; }

    public DayPhase Phase
    {
        get
        {
            if (hour >= DawnStartHour && hour < DayStartHour) return DayPhase.Dawn;
            if (hour >= DayStartHour && hour < SunsetStartHour) return DayPhase.Day;
            if (hour >= SunsetStartHour && hour < NightStartHour) return DayPhase.Sunset;
            return DayPhase.Night;
        }
    }

    public bool IsNight => Phase == DayPhase.Night;

    public string PhaseName
    {
        get
        {
            switch (Phase)
            {
                case DayPhase.Dawn: return "Світанок";
                case DayPhase.Day: return "День";
                case DayPhase.Sunset: return "Захід сонця";
                default: return "Ніч";
            }
        }
    }

    // Формат 24 години: 00:00 … 23:59
    public string ClockText
    {
        get
        {
            int totalMinutes = Mathf.FloorToInt(hour * 60f) % (24 * 60);
            return $"{totalMinutes / 60:00}:{totalMinutes % 60:00}";
        }
    }

    public event Action<bool> OnNightChanged;
    public event Action<int> OnNewDay;

    void Awake()
    {
        Instance = this;
        hour = Mathf.Repeat(startHour, 24f);
        lastNight = IsNight;
        ApplyLight();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        float speed = timeScale;
        IsFastForward = debugKeys && Input.GetKey(fastForwardKey);
        if (IsFastForward)
        {
            bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            speed *= shift ? fastForwardShiftMultiplier : fastForwardMultiplier;
        }

        hour += Time.deltaTime * speed / secondsPerHour;
        while (hour >= 24f)
        {
            hour -= 24f;
            Day++;
            OnNewDay?.Invoke(Day);
        }

        if (IsNight != lastNight)
        {
            lastNight = IsNight;
            OnNightChanged?.Invoke(lastNight);
        }
        ApplyLight();
    }

    void ApplyLight()
    {
        if (globalLight == null) return;
        Evaluate(hour, out Color c, out float i);
        globalLight.color = c;
        globalLight.intensity = i;
    }

    // Плавні переходи між фазами
    void Evaluate(float h, out Color color, out float intensity)
    {
        // Світанок 05:00–07:00: ніч → м'яке ранкове світло → день
        if (h >= 5f && h < 5.75f) Lerp(nightColor, nightIntensity, dawnColor, dawnIntensity, (h - 5f) / 0.75f, out color, out intensity);
        else if (h >= 5.75f && h < 6.25f) { color = dawnColor; intensity = dawnIntensity; }
        else if (h >= 6.25f && h < 7f) Lerp(dawnColor, dawnIntensity, dayColor, dayIntensity, (h - 6.25f) / 0.75f, out color, out intensity);
        // День 07:00–18:00
        else if (h >= 7f && h < 18f) { color = dayColor; intensity = dayIntensity; }
        // Захід 18:00–20:30: день → золотисто-помаранчевий → ніч
        else if (h >= 18f && h < 18.75f) Lerp(dayColor, dayIntensity, sunsetColor, sunsetIntensity, (h - 18f) / 0.75f, out color, out intensity);
        else if (h >= 18.75f && h < 19.75f) { color = sunsetColor; intensity = sunsetIntensity; }
        else if (h >= 19.75f && h < 20.5f) Lerp(sunsetColor, sunsetIntensity, nightColor, nightIntensity, (h - 19.75f) / 0.75f, out color, out intensity);
        // Ніч 20:30–05:00
        else { color = nightColor; intensity = nightIntensity; }
    }

    static void Lerp(Color a, float ia, Color b, float ib, float t, out Color c, out float i)
    {
        t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));
        c = Color.Lerp(a, b, t);
        i = Mathf.Lerp(ia, ib, t);
    }
}
