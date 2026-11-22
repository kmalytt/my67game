using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Меню паузи: Esc або кнопка «II» у кутку. Time.timeScale = 0, поки вікно відкрите.
public class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [SerializeField] GameObject panel;
    [SerializeField] Button pauseButton;
    [SerializeField] Button resumeButton;
    [SerializeField] Button mainMenuButton;
    [SerializeField] Button quitButton;
    [SerializeField] string mainMenuScene = "MainMenu";

    void Awake()
    {
        IsPaused = false;
        if (panel != null) panel.SetActive(false);
        if (pauseButton != null) pauseButton.onClick.AddListener(Pause);
        if (resumeButton != null) resumeButton.onClick.AddListener(Resume);
        if (mainMenuButton != null) mainMenuButton.onClick.AddListener(ToMainMenu);
        if (quitButton != null) quitButton.onClick.AddListener(QuitGame);
    }

    void OnDestroy()
    {
        if (IsPaused)
        {
            IsPaused = false;
            Time.timeScale = 1f;
        }
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (IsPaused) { Resume(); return; }
        // Esc спершу закриває відкрите вікно або рюкзак, і лише потім ставить гру на паузу
        if (GameWindow.AnyOpen || GameWindow.LastEscapeCloseFrame == Time.frameCount) return;
        if (InventoryUI.IsBackpackOpen && InventoryUI.Instance != null)
        {
            InventoryUI.Instance.SetBackpack(false);
            return;
        }
        Pause();
    }

    public void Pause()
    {
        if (IsPaused) return;
        GameWindow.CloseAll();
        if (InventoryUI.Instance != null) InventoryUI.Instance.SetBackpack(false);
        IsPaused = true;
        Time.timeScale = 0f;
        panel.SetActive(true);
        transform.SetAsLastSibling();
    }

    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        panel.SetActive(false);
    }

    public void ToMainMenu()
    {
        Resume();
        SceneManager.LoadScene(mainMenuScene);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
