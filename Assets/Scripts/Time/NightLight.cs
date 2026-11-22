using UnityEngine;
using UnityEngine.Rendering.Universal;

// Світло, що вмикається вночі (20:30) і вимикається о 05:00 (з коротким плавним переходом)
[RequireComponent(typeof(Light2D))]
public class NightLight : MonoBehaviour
{
    [SerializeField] float onIntensity = 1f;
    [SerializeField] float fadeSeconds = 1.5f;

    Light2D light2D;

    void Awake()
    {
        light2D = GetComponent<Light2D>();
    }

    void Start()
    {
        bool night = TimeManager.Instance != null && TimeManager.Instance.IsNight;
        light2D.intensity = night ? onIntensity : 0f;
        light2D.enabled = night;
    }

    void Update()
    {
        bool night = TimeManager.Instance != null && TimeManager.Instance.IsNight;
        float target = night ? onIntensity : 0f;
        float step = fadeSeconds > 0f ? onIntensity / fadeSeconds * Time.deltaTime : onIntensity;
        light2D.intensity = Mathf.MoveTowards(light2D.intensity, target, step);
        light2D.enabled = light2D.intensity > 0.001f;
    }
}
