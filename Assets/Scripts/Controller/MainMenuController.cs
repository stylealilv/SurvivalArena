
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

    public void StartNewGame()
    {
        GameSaveSystem.ClearProgress();

        if (GameSession.Instance == null)
        {
            Debug.LogError("GameSession chưa được khởi tạo!");
            return;
        }

        GameSession.Instance.ClearSelectedCharacter();

        // New Game sẽ cần hiện Tutorial.
        GameSession.Instance.SetTutorialPending(true);

        GameSaveSystem.SetPendingWave(1);

        LoadScene(characterSelectionSceneName);
    }

    public void ResumeGame()
    {
        if (!GameSaveSystem.HasSavedProgress)
        {
            Debug.LogWarning("Không có tiến trình để Resume!");
            UpdateResumeButton();
            return;
        }

        if (GameSession.Instance == null)
        {
            Debug.LogError("GameSession không tồn tại!");
            return;
        }

        if (GameSession.Instance.SelectedCharacter == null)
        {
            Debug.LogError(
                "Không khôi phục được nhân vật đã lưu. Không thể Resume!"
            );
            return;
        }

        // Resume sẽ không hiện Tutorial.
        GameSession.Instance.SetTutorialPending(false);

        int savedWave = GameSaveSystem.SavedWave;

        GameSaveSystem.SetPendingWave(savedWave);

        Debug.Log(
            "Resume từ Wave " + savedWave +
            " với nhân vật " +
            GameSession.Instance.SelectedCharacter.characterName
        );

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

        Time.timeScale = 1f;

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
