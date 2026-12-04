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

    private bool isPaused = false;

    private void Start()
    {
        // Đảm bảo game không bị giữ ở trạng thái tạm dừng.
        Time.timeScale = 1f;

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

    private void HandleEscapeKey()
    {
        // Nếu đang mở Option thì ESC quay lại Pause Menu.
        if (isPaused && optionPanel != null && optionPanel.activeSelf)
        {
            CloseOption();
            return;
        }

        // Nếu game chưa tạm dừng thì mở Pause.
        if (!isPaused)
        {
            PauseGame();
        }
        else
        {
            // Nếu đang Pause thì tiếp tục game.
            ResumeGame();
        }
    }

    public void PauseGame()
    {
        if (isPaused)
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
        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void OpenOption()
    {
        if (!isPaused)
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
        // Lưu lại Wave hiện tại.
        if (waveManager != null)
        {
            int currentWave = waveManager.CurrentWaveNumber;

            if (currentWave >= 1)
            {
                GameSaveSystem.SaveWave(currentWave);
            }
            else
            {
                Debug.LogWarning("Wave hiện tại không hợp lệ, không thể lưu tiến trình.");
            }
        }
        else
        {
            Debug.LogError("Chưa gán WaveManager vào PauseController!");
        }

        // Phải bỏ trạng thái Pause trước khi chuyển Scene.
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