using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LosePanelUI : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject waveTimerPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject crateSelectionPanel;

    [Header("World Objects (Tự tìm nếu để trống)")]
    [SerializeField] private GameObject arenaFloor;
    [SerializeField] private GameObject arenaWall;

    [Header("Lose Panel Components")]
    [SerializeField] private VictoryOwnedItemsUI loseOwnedItemsUI;
    [SerializeField] private Button backToMenuButton;
    [SerializeField] private Button playAgainButton;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";
    [SerializeField] private string characterSelectionSceneName = "CharacterSelection";

    private CharacterHealth playerHealth;
    private bool isShowingLosePanel = false;

    // Update: Thuộc tính công khai để PauseManager kiểm tra không cho mở/đóng Pause khi đã thua
    public bool IsShowingLosePanel => isShowingLosePanel;

    private void Awake()
    {
        AutoFindReferencesIfMissing();

        if (losePanel != null)
        {
            losePanel.SetActive(false);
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

        if (isShowingLosePanel || (losePanel != null && losePanel.activeSelf))
        {
            HideAllGameplayPanels();

            // Update: Giữ cứng Time.timeScale = 0f, chống PauseMenu bật lại Time.timeScale = 1f khi bấm ESC
            if (Time.timeScale != 0f)
            {
                Time.timeScale = 0f;
            }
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

        if (playAgainButton != null)
        {
            playAgainButton.onClick.RemoveListener(PlayAgain);
        }
    }

    private void AutoFindReferencesIfMissing()
    {
        if (arenaFloor == null)
            arenaFloor = GameObject.Find("ArenaFloor");

        if (arenaWall == null)
            arenaWall = GameObject.Find("ArenaWall");

        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        Transform root = canvas.transform;
        if (hudPanel == null)
        {
            Transform t = root.Find("HUDPanel");
            if (t != null) hudPanel = t.gameObject;
        }
        if (waveTimerPanel == null)
        {
            Transform t = root.Find("WaveTimerPanel");
            if (t != null) waveTimerPanel = t.gameObject;
        }
        if (pausePanel == null)
        {
            Transform t = root.Find("PausePanel");
            if (t != null) pausePanel = t.gameObject;
        }
        if (victoryPanel == null)
        {
            Transform t = root.Find("VictoryPanel");
            if (t != null) victoryPanel = t.gameObject;
        }
        if (shopPanel == null)
        {
            Transform t = root.Find("ShopPanel");
            if (t != null) shopPanel = t.gameObject;
        }
        if (crateSelectionPanel == null)
        {
            Transform t = root.Find("CrateSelectionPanel");
            if (t != null) crateSelectionPanel = t.gameObject;
        }
    }

    private void HideAllGameplayPanels()
    {
        if (hudPanel != null && hudPanel.activeSelf) hudPanel.SetActive(false);
        if (waveTimerPanel != null && waveTimerPanel.activeSelf) waveTimerPanel.SetActive(false);
        if (victoryPanel != null && victoryPanel.activeSelf) victoryPanel.SetActive(false);
        if (pausePanel != null && pausePanel.activeSelf) pausePanel.SetActive(false);
        if (shopPanel != null && shopPanel.activeSelf) shopPanel.SetActive(false);
        if (crateSelectionPanel != null && crateSelectionPanel.activeSelf) crateSelectionPanel.SetActive(false);
    }

    private void HideGameplayWorld()
    {
        if (arenaFloor != null)
            arenaFloor.SetActive(false);

        if (arenaWall != null)
            arenaWall.SetActive(false);

        // Giữ Character(Clone) active để StatsPanel đọc được CharacterStats, nhưng tắt di chuyển, vũ khí và hình ảnh
        if (playerHealth != null)
        {
            foreach (SpriteRenderer sr in playerHealth.GetComponentsInChildren<SpriteRenderer>())
            {
                sr.enabled = false;
            }

            // Update: Vô hiệu hóa điều khiển di chuyển và hệ thống vũ khí của nhân vật khi thua
            CharacterMovement movement = playerHealth.GetComponent<CharacterMovement>();
            if (movement != null) movement.enabled = false;

            WeaponInventory weaponInventory = playerHealth.GetComponent<WeaponInventory>();
            if (weaponInventory != null) weaponInventory.enabled = false;

            foreach (MonoBehaviour weaponScript in playerHealth.GetComponentsInChildren<MonoBehaviour>())
            {
                if (weaponScript != null &&
                    weaponScript != this &&
                    weaponScript.GetType().Name.Contains("Weapon"))
                {
                    weaponScript.enabled = false;
                }
            }
        }

        EnemyHealth[] enemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);
        foreach (EnemyHealth enemy in enemies)
        {
            if (enemy != null)
                enemy.gameObject.SetActive(false);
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
        isShowingLosePanel = true;

        WaveManager waveManager = FindFirstObjectByType<WaveManager>();
        if (waveManager != null)
        {
            waveManager.MarkRunFinished();
        }
        else
        {
            GameSaveSystem.ClearProgress();
        }

        AutoFindReferencesIfMissing();
        HideAllGameplayPanels();
        HideGameplayWorld();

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
        GameSaveSystem.ClearProgress();
        isShowingLosePanel = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void PlayAgain()
    {
        GameSaveSystem.BeginNewRun();
        isShowingLosePanel = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(characterSelectionSceneName);
    }
}