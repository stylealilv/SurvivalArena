using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject pauseContentPanel;
    [SerializeField] private GameObject optionPanel;

    [Header("Game Settings")]
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    private LosePanelUI losePanelUI; // Update
    private bool isPaused = false;

    private void Start()
    {
        Time.timeScale = 1f;

        losePanelUI = FindFirstObjectByType<LosePanelUI>(); // Update

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (pauseContentPanel != null)
            pauseContentPanel.SetActive(true);

        if (optionPanel != null)
            optionPanel.SetActive(false);

        isPaused = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            HandleEscapeKey();
        }
    }

    // Update: Kiểm tra xem màn hình thua đã mở chưa để vô hiệu hóa Pause
    private bool IsGameOver()
    {
        if (losePanelUI == null)
            losePanelUI = FindFirstObjectByType<LosePanelUI>();

        return losePanelUI != null && losePanelUI.IsShowingLosePanel;
    }

    private void HandleEscapeKey()
    {
        // Update: Không cho mở hoặc đóng Pause (tránh bật lại Time.timeScale = 1f) khi đã thua
        if (IsGameOver())
            return;

        if (isPaused && optionPanel != null && optionPanel.activeSelf)
        {
            CloseOption();
            return;
        }

        if (!isPaused)
        {
            PauseGame();
        }
        else
        {
            ResumeGame();
        }
    }

    public void PauseGame()
    {
        if (isPaused || IsGameOver()) // Update
            return;

        isPaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(true);

        if (pauseContentPanel != null)
            pauseContentPanel.SetActive(true);

        if (optionPanel != null)
            optionPanel.SetActive(false);
    }

    public void ResumeGame()
    {
        if (IsGameOver()) // Update: Không cho ResumeGame bật lại Time.timeScale = 1f khi đã thua
            return;

        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void OpenOption()
    {
        if (!isPaused || IsGameOver()) // Update
            return;

        if (pauseContentPanel != null)
            pauseContentPanel.SetActive(false);

        if (optionPanel != null)
            optionPanel.SetActive(true);
    }

    public void CloseOption()
    {
        if (optionPanel != null)
            optionPanel.SetActive(false);

        if (pauseContentPanel != null)
            pauseContentPanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        if (waveManager == null)
            waveManager = FindFirstObjectByType<WaveManager>();

        if (waveManager != null)
        {
            waveManager.SaveCurrentRunSnapshot();
        }
        else
        {
            Debug.LogError("Chưa gán WaveManager vào PauseController!");
        }

        Time.timeScale = 1f;
        isPaused = false;

        if (string.IsNullOrEmpty(mainMenuSceneName))
        {
            Debug.LogError("Chưa thiết lập tên Main Menu Scene!");
            return;
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }
}