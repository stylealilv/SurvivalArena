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
        GameSaveSystem.ForceReloadFromDisk();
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

        LoadScene(characterSelectionSceneName);
    }

    public void ResumeGame()
    {
        GameSaveSystem.ForceReloadFromDisk();

        if (!CanResumeGame())
        {
            Debug.LogWarning("Không có tiến trình hợp lệ để Resume!");
            UpdateResumeButton();
            return;
        }

        // Resume sẽ không hiện Tutorial.
        GameSession.Instance.SetTutorialPending(false);

        Debug.Log(
            "Resume từ Wave " + GameSaveSystem.SavedWave +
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

    private bool CanResumeGame()
    {
        return GameSaveSystem.HasSavedProgress &&
               GameSession.Instance != null &&
               GameSession.Instance.SelectedCharacter != null;
    }

    private void UpdateResumeButton()
    {
        if (resumeButton == null)
            return;

        resumeButton.gameObject.SetActive(CanResumeGame());
    }
}