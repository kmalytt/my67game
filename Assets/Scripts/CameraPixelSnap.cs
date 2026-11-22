using Unity.Cinemachine;
using UnityEngine;

// Прив'язує позицію камери до сітки пікселів ЕКРАНА (а не арт-пікселів) після оновлення Cinemachine.
// Камера рухається плавно (крок 1 екранний піксель), а point-filter спрайти не "мерехтять",
// бо світ щокадру зсувається на ціле число екранних пікселів.
[RequireComponent(typeof(Camera))]
public class CameraPixelSnap : MonoBehaviour
{
    Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void OnEnable()
    {
        CinemachineCore.CameraUpdatedEvent.AddListener(OnCameraUpdated);
    }

    void OnDisable()
    {
        CinemachineCore.CameraUpdatedEvent.RemoveListener(OnCameraUpdated);
    }

    void OnCameraUpdated(CinemachineBrain brain)
    {
        if (brain == null || brain.OutputCamera != cam || !cam.orthographic || cam.pixelHeight <= 0)
        {
            return;
        }

        float unitsPerScreenPixel = 2f * cam.orthographicSize / cam.pixelHeight;
        Vector3 p = transform.position;
        p.x = Mathf.Round(p.x / unitsPerScreenPixel) * unitsPerScreenPixel;
        p.y = Mathf.Round(p.y / unitsPerScreenPixel) * unitsPerScreenPixel;
        transform.position = p;
    }
}
