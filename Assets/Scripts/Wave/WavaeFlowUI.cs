
using UnityEngine;
using UnityEngine.UI;

public class WaveFlowUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private CharacterSpawner characterSpawner;
    [SerializeField] private WaveEndProcessor waveEndProcessor;

    [Header("UI Panels")]
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject waveTimerPanel;
    [SerializeField] private GameObject crateSelectionPanel;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject victoryPanel;

    [Header("Continue Button")]
    [SerializeField] private Button continueButton;

    private CharacterMovement playerMovement;

    private void Awake()
    {
        SetPanel(hudPanel, false);
        SetPanel(waveTimerPanel, false);
        SetPanel(crateSelectionPanel, false);
        SetPanel(shopPanel, false);
        SetPanel(victoryPanel, false);

        if (continueButton != null)
            continueButton.interactable = false;
    }

    private void OnEnable()
    {
        if (waveManager == null)
            waveManager = FindFirstObjectByType<WaveManager>();

        if (waveEndProcessor == null)
            waveEndProcessor = FindFirstObjectByType<WaveEndProcessor>();

        if (waveManager == null)
        {
            Debug.LogError("WaveFlowUI không tìm thấy WaveManager!", this);
            return;
        }

        waveManager.OnWaveStarted += HandleWaveStarted;
        waveManager.OnWaveEnded += HandleWaveEnded;
        waveManager.OnShopStarted += HandleShopStarted;
        waveManager.OnAllWavesCompleted += HandleAllWavesCompleted;

        if (waveEndProcessor != null)
        {
            waveEndProcessor.OnResourceCollectionCompleted +=
                HandleResourceCollectionCompleted;
        }
        else
        {
            Debug.LogError("WaveFlowUI không tìm thấy WaveEndProcessor!", this);
        }

        if (continueButton != null)
            continueButton.onClick.AddListener(HandleContinueClicked);
        else
            Debug.LogError("Continue Button chưa được gán!", this);
    }

    private void Start()
    {
        RefreshPlayerMovement();

        if (waveManager == null)
            return;

        switch (waveManager.CurrentState)
        {
            case WaveManager.WaveState.Combat:
                HandleWaveStarted(
                    waveManager.CurrentWaveData,
                    waveManager.CurrentWaveNumber
                );
                break;

            case WaveManager.WaveState.WaveEndProcessing:
                HandleWaveEnded(waveManager.CurrentWaveNumber);
                break;

            case WaveManager.WaveState.Shop:
                HandleShopStarted(waveManager.CurrentWaveNumber);
                break;

            case WaveManager.WaveState.AllWavesCompleted:
                HandleAllWavesCompleted();
                break;
        }
    }

    private void OnDisable()
    {
        if (waveManager != null)
        {
            waveManager.OnWaveStarted -= HandleWaveStarted;
            waveManager.OnWaveEnded -= HandleWaveEnded;
            waveManager.OnShopStarted -= HandleShopStarted;
            waveManager.OnAllWavesCompleted -= HandleAllWavesCompleted;
        }

        if (waveEndProcessor != null)
        {
            waveEndProcessor.OnResourceCollectionCompleted -=
                HandleResourceCollectionCompleted;
        }

        if (continueButton != null)
            continueButton.onClick.RemoveListener(HandleContinueClicked);
    }

    // =========================================
    // PLAYER MOVEMENT
    // =========================================

    private void RefreshPlayerMovement()
    {
        if (characterSpawner == null)
            characterSpawner = FindFirstObjectByType<CharacterSpawner>();

        if (characterSpawner != null)
        {
            playerMovement = characterSpawner.SpawnedCharacterMovement;
        }
        else
        {
            Debug.LogError(
                "WaveFlowUI không tìm thấy CharacterSpawner!",
                this
            );
        }
    }

    // =========================================
    // UI HELPERS
    // =========================================

    private void SetPanel(GameObject panel, bool active)
    {
        if (panel != null)
            panel.SetActive(active);
    }

    private void HideGameplayUI()
    {
        SetPanel(hudPanel, false);
        SetPanel(waveTimerPanel, false);
    }

    private void ShowGameplayUI()
    {
        SetPanel(hudPanel, true);
        SetPanel(waveTimerPanel, true);
    }

    private void HideCrateSelectionPanel()
    {
        SetPanel(crateSelectionPanel, false);
    }

    private void HideShopPanel()
    {
        SetPanel(shopPanel, false);

        if (continueButton != null)
            continueButton.interactable = false;
    }

    private void HideVictoryPanel()
    {
        SetPanel(victoryPanel, false);
    }

    // =========================================
    // WAVE STARTED
    // =========================================

    private void HandleWaveStarted(WaveData data, int waveNumber)
    {
        RefreshPlayerMovement();

        ShowGameplayUI();

        HideCrateSelectionPanel();
        HideShopPanel();
        HideVictoryPanel();

        if (playerMovement != null)
            playerMovement.SetMovementEnabled(true);
    }

    // =========================================
    // WAVE ENDED
    // =========================================

    private void HandleWaveEnded(int waveNumber)
    {
        RefreshPlayerMovement();

        // Vẫn giữ Gameplay UI trong lúc hút tài nguyên.
        ShowGameplayUI();

        // Chưa cho Shop hoặc Victory xuất hiện.
        HideShopPanel();
        HideVictoryPanel();

        // Chỉ khóa di chuyển, không ẩn HUD.
        if (playerMovement != null)
            playerMovement.SetMovementEnabled(false);
    }

    // =========================================
    // RESOURCE COLLECTION COMPLETED
    // =========================================

    private void HandleResourceCollectionCompleted()
    {
        Debug.Log(
            "Đã thu gom xong tài nguyên. Đang ẩn Gameplay UI!",
            this
        );

        // Lúc này EXP và Gold đã được cộng vào Storage.
        HideGameplayUI();
    }

    // =========================================
    // SHOP STARTED
    // =========================================

    private void HandleShopStarted(int waveNumber)
    {
        RefreshPlayerMovement();

        HideGameplayUI();
        HideCrateSelectionPanel();

        SetPanel(shopPanel, true);

        if (playerMovement != null)
            playerMovement.SetMovementEnabled(false);

        if (continueButton != null)
            continueButton.interactable = true;
    }

    // =========================================
    // CONTINUE BUTTON
    // =========================================

    private void HandleContinueClicked()
    {
        if (waveManager == null)
            return;

        if (waveManager.CurrentState != WaveManager.WaveState.Shop)
            return;

        if (continueButton != null)
            continueButton.interactable = false;

        if (characterSpawner != null)
            characterSpawner.ReturnCharacterToSpawnPosition();

        waveManager.StartNextWave();
    }

    // =========================================
    // ALL WAVES COMPLETED
    // =========================================

    private void HandleAllWavesCompleted()
    {
        Debug.Log("Tất cả Wave đã hoàn thành!");

        RefreshPlayerMovement();

        HideGameplayUI();
        HideCrateSelectionPanel();
        HideShopPanel();

        SetPanel(victoryPanel, true);

        if (playerMovement != null)
            playerMovement.SetMovementEnabled(false);
    }
}
