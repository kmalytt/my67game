using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Головне меню: «Почати гру» завантажує галявину, «Вийти» закриває гру
public class MainMenuController : MonoBehaviour
{
    [SerializeField] string gameScene = "SampleScene";
    [SerializeField] Button startButton;
    [SerializeField] Button quitButton;

    void Awake()
    {
        Time.timeScale = 1f;
        if (startButton != null) startButton.onClick.AddListener(StartGame);
        if (quitButton != null) quitButton.onClick.AddListener(QuitGame);
    }

    public void StartGame()
    {
        // Нова гра: скидаємо золото з попередньої сесії
        if (CurrencyManager.Instance != null) Destroy(CurrencyManager.Instance.gameObject);
        SceneManager.LoadScene(gameScene);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
