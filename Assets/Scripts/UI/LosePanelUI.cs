using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LosePanelUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject waveTimerPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private VictoryOwnedItemsUI loseOwnedItemsUI;
    [SerializeField] private Button backToMenuButton;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    private CharacterHealth playerHealth;

    private void Awake()
    {
        if (losePanel != null)
        {
            losePanel.SetActive(false);
        }

        if (backToMenuButton != null)
        {
            backToMenuButton.onClick.RemoveListener(BackToMainMenu);
            backToMenuButton.onClick.AddListener(BackToMainMenu);
        }
    }

    private void Start()
    {
        BindPlayerHealth();
    }

    private void Update()
    {
        if (playerHealth == null)
        {
            BindPlayerHealth();
        }
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDied -= HandlePlayerDied;
        }

        if (backToMenuButton != null)
        {
            backToMenuButton.onClick.RemoveListener(BackToMainMenu);
        }
    }

    private void BindPlayerHealth()
    {
        playerHealth = FindFirstObjectByType<CharacterHealth>();
        if (playerHealth != null)
        {
            playerHealth.OnDied -= HandlePlayerDied;
            playerHealth.OnDied += HandlePlayerDied;
        }
    }

    private void HandlePlayerDied()
    {
        if (hudPanel != null)
        {
            hudPanel.SetActive(false);
        }

        if (waveTimerPanel != null)
        {
            waveTimerPanel.SetActive(false);
        }

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        if (losePanel != null)
        {
            losePanel.SetActive(true);
            losePanel.transform.SetAsLastSibling();
        }

        if (loseOwnedItemsUI != null)
        {
            loseOwnedItemsUI.RefreshOwnedItems();
        }

        Time.timeScale = 0f;
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}