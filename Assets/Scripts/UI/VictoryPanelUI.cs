using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VictoryPanelUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject arenaFloor;
    [SerializeField] private VictoryOwnedItemsUI victoryOwnedItemsUI;
    [SerializeField] private Button backToMenuButton;
    [SerializeField] private Button playAgainButton;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";
    [SerializeField] private string characterSelectionSceneName = "CharacterSelection";

    private void Awake()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }

        if (backToMenuButton != null)
        {
            backToMenuButton.onClick.RemoveListener(BackToMainMenu);
            backToMenuButton.onClick.AddListener(BackToMainMenu);
        }

        if (playAgainButton != null)
        {
            playAgainButton.onClick.RemoveListener(PlayAgain);
            playAgainButton.onClick.AddListener(PlayAgain);
        }
    }

    private void OnEnable()
    {
        if (waveManager == null)
        {
            waveManager = FindFirstObjectByType<WaveManager>();
        }

        if (waveManager != null)
        {
            waveManager.OnAllWavesCompleted -= HandleAllWavesCompleted;
            waveManager.OnAllWavesCompleted += HandleAllWavesCompleted;
        }
    }

    private void OnDisable()
    {
        if (waveManager != null)
        {
            waveManager.OnAllWavesCompleted -= HandleAllWavesCompleted;
        }
    }

    private void OnDestroy()
    {
        if (backToMenuButton != null)
        {
            backToMenuButton.onClick.RemoveListener(BackToMainMenu);
        }

        if (playAgainButton != null)
        {
            playAgainButton.onClick.RemoveListener(PlayAgain);
        }
    }

    private void HandleAllWavesCompleted()
    {
        if (arenaFloor != null)
        {
            arenaFloor.SetActive(false);
        }

        // Ẩn hình ảnh nhân vật và vũ khí nhưng vẫn giữ Character(Clone) active để bảng Stats đọc được chỉ số
        CharacterHealth player = FindFirstObjectByType<CharacterHealth>();
        if (player != null)
        {
            foreach (SpriteRenderer sr in player.GetComponentsInChildren<SpriteRenderer>())
            {
                sr.enabled = false;
            }
        }

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
            victoryPanel.transform.SetAsLastSibling();
        }

        if (victoryOwnedItemsUI != null)
        {
            victoryOwnedItemsUI.RefreshOwnedItems();
        }

        Time.timeScale = 0f;
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(characterSelectionSceneName);
    }
}