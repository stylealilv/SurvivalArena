
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string characterSelectionSceneName = "CharacterSelectionScene";
    [SerializeField] private string gameplaySceneName = "GamePlay";

    [Header("Main Menu Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button optionButton;
    [SerializeField] private Button exitButton;

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject optionPanel;

    private void Start()
    {
        UpdateResumeButton();

        if (optionPanel != null)
            optionPanel.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
    }

    // START: Chuyển sang Character Selection.
    public void StartNewGame()
    {
        GameSaveSystem.ClearProgress();

        // Game mới sẽ bắt đầu từ Wave 1.
        GameSaveSystem.SetPendingWave(1);

        LoadScene(characterSelectionSceneName);
    }

    // RESUME: Chuyển thẳng vào GamePlay tại Wave đã lưu.
    public void ResumeGame()
    {
        if (!GameSaveSystem.HasSavedProgress)
        {
            Debug.LogWarning("Không có tiến trình để Resume!");
            UpdateResumeButton();
            return;
        }

        int savedWave = GameSaveSystem.SavedWave;

        GameSaveSystem.SetPendingWave(savedWave);

        Debug.Log($"Resume từ Wave {savedWave}");

        LoadScene(gameplaySceneName);
    }

    public void OpenOption()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        if (optionPanel != null)
            optionPanel.SetActive(true);
    }

    public void CloseOption()
    {
        if (optionPanel != null)
            optionPanel.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
    }

    public void ExitGame()
    {
        Debug.Log("Đang thoát game...");
        Application.Quit();
    }

    private void LoadScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("Tên Scene chưa được thiết lập!");
            return;
        }

        SceneManager.LoadScene(sceneName);
    }

    private void UpdateResumeButton()
    {
        if (resumeButton == null)
            return;

        resumeButton.gameObject.SetActive(
            GameSaveSystem.HasSavedProgress
        );
    }
}
