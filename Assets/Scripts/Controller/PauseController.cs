using System.Reflection;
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
        if (waveManager == null)
            waveManager = FindFirstObjectByType<WaveManager>();

        if (waveManager != null)
        {
            int currentWave = waveManager.CurrentWaveNumber;

            if (currentWave >= 1)
            {
                PlayerResourceStorage resourceStorage = FindFirstObjectByType<PlayerResourceStorage>();
                PlayerItemInventory itemInventory = FindFirstObjectByType<PlayerItemInventory>();

                int currentGold = resourceStorage != null ? resourceStorage.CurrentGold : 0;
                int currentLevel = 1;
                int currentExp = 0;

                if (itemInventory != null)
                {
                    ReadPlayerLevelAndExp(itemInventory.gameObject, out currentLevel, out currentExp);
                }

                GameSaveSystem.SaveRunProgress(
                    currentWave,
                    currentGold,
                    currentLevel,
                    currentExp,
                    itemInventory != null ? itemInventory.OwnedItems : null
                );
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

        Time.timeScale = 1f;
        isPaused = false;

        if (string.IsNullOrEmpty(mainMenuSceneName))
        {
            Debug.LogError("Chưa thiết lập tên Main Menu Scene!");
            return;
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void ReadPlayerLevelAndExp(GameObject playerObj, out int level, out int exp)
    {
        level = 1;
        exp = 0;

        foreach (MonoBehaviour mb in playerObj.GetComponents<MonoBehaviour>())
        {
            if (mb == null) continue;
            var type = mb.GetType();

            var lvProp = type.GetProperty("CurrentLevel") ?? type.GetProperty("Level");
            if (lvProp != null && lvProp.PropertyType == typeof(int))
            {
                level = (int)lvProp.GetValue(mb);
                var expProp = type.GetProperty("CurrentExp") ?? type.GetProperty("CurrentEXP");
                if (expProp != null && expProp.PropertyType == typeof(int))
                    exp = (int)expProp.GetValue(mb);
                return;
            }

            var lvField = type.GetField("currentLevel", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                       ?? type.GetField("level", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (lvField != null && lvField.FieldType == typeof(int))
            {
                level = (int)lvField.GetValue(mb);
                var expField = type.GetField("currentExp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                            ?? type.GetField("currentEXP", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (expField != null && expField.FieldType == typeof(int))
                    exp = (int)expField.GetValue(mb);
                return;
            }
        }
    }
}