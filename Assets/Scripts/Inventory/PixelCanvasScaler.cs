using UnityEngine;
using UnityEngine.UI;

// Цілочисельний масштаб UI (як у Pixel Perfect Camera), щоб піксельна графіка не розмивалась
[RequireComponent(typeof(CanvasScaler))]
public class PixelCanvasScaler : MonoBehaviour
{
    [SerializeField] int referenceWidth = 480;
    [SerializeField] int referenceHeight = 270;

    CanvasScaler scaler;

    void Awake()
    {
        scaler = GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
    }

    void Update()
    {
        int scale = Mathf.Max(1, Mathf.FloorToInt(Mathf.Min((float)Screen.width / referenceWidth, (float)Screen.height / referenceHeight)));
        if (!Mathf.Approximately(scaler.scaleFactor, scale)) scaler.scaleFactor = scale;
    }
}
