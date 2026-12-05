using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryPanelUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private VictoryOwnedItemsUI victoryOwnedItemsUI;

        [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    private void Awake()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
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

    private void HandleAllWavesCompleted()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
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
}