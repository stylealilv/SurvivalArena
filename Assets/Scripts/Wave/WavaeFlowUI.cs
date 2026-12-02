
using UnityEngine;
using UnityEngine.UI;

public class WaveFlowUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private CharacterSpawner characterSpawner;

    [Header("UI Panels")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject victoryPanel;

    [Header("Continue Button")]
    [SerializeField] private Button continueButton;

    private CharacterMovement playerMovement;

    private void Awake()
    {
        if (shopPanel != null)
            shopPanel.SetActive(false);

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        if (continueButton != null)
            continueButton.interactable = false;
    }

    private void OnEnable()
    {
        if (waveManager == null)
            waveManager = FindFirstObjectByType<WaveManager>();

        if (waveManager == null)
        {
            Debug.LogError("WaveFlowUI không tìm thấy WaveManager!", this);
            return;
        }

        waveManager.OnWaveStarted += HandleWaveStarted;
        waveManager.OnShopStarted += HandleShopStarted;
        waveManager.OnAllWavesCompleted += HandleAllWavesCompleted;

        if (continueButton != null)
        {
            continueButton.onClick.AddListener(HandleContinueClicked);
        }
        else
        {
            Debug.LogError("Continue Button chưa được gán!", this);
        }
    }

    private void Start()
    {
        if (characterSpawner == null)
        {
            characterSpawner =
                FindFirstObjectByType<CharacterSpawner>();
        }

        if (characterSpawner != null)
        {
            playerMovement =
                characterSpawner.SpawnedCharacterMovement;
        }
        else
        {
            Debug.LogError(
                "WaveFlowUI không tìm thấy CharacterSpawner!",
                this
            );
        }
    }

    private void OnDisable()
    {
        if (waveManager != null)
        {
            waveManager.OnWaveStarted -= HandleWaveStarted;
            waveManager.OnShopStarted -= HandleShopStarted;
            waveManager.OnAllWavesCompleted -= HandleAllWavesCompleted;
        }

        if (continueButton != null)
        {
            continueButton.onClick.RemoveListener(HandleContinueClicked);
        }
    }

    private void HandleWaveStarted(WaveData data, int waveNumber)
    {
        Debug.Log($"WaveFlowUI nhận sự kiện bắt đầu Wave {waveNumber}");

        if (playerMovement != null)
            playerMovement.SetMovementEnabled(true);

        HideShopPanel();
        HideVictoryPanel();
    }

    private void HandleShopStarted(int waveNumber)
    {
        Debug.Log($"Hiển thị Shop sau Wave {waveNumber}");

        // Lấy lại CharacterSpawner nếu chưa có
        if (characterSpawner == null)
        {
            characterSpawner =
                FindFirstObjectByType<CharacterSpawner>();
        }

        // Lấy PlayerMovement tại thời điểm Shop mở
        if (characterSpawner != null)
        {
            playerMovement =
                characterSpawner.SpawnedCharacterMovement;
        }

        // Khóa Player
        if (playerMovement != null)
        {
            playerMovement.SetMovementEnabled(false);
            Debug.Log("ĐÃ KHÓA DI CHUYỂN PLAYER!");
        }
        else
        {
            Debug.LogError("KHÔNG TÌM THẤY PLAYER MOVEMENT!");
        }

        if (shopPanel != null)
            shopPanel.SetActive(true);

        if (continueButton != null)
            continueButton.interactable = true;
    }

    private void HideShopPanel()
    {
        if (shopPanel != null)
            shopPanel.SetActive(false);

        if (continueButton != null)
            continueButton.interactable = false;
    }

    private void HandleContinueClicked()
    {
        if (waveManager == null)
            return;

        if (waveManager.CurrentState != WaveManager.WaveState.Shop)
        {
            Debug.LogWarning(
                "Không thể Continue khi chưa ở trạng thái Shop!",
                this
            );

            return;
        }

        if (continueButton != null)
            continueButton.interactable = false;

        // Đưa Player về vị trí Spawn ban đầu
        if (characterSpawner != null)
        {
            characterSpawner.ReturnCharacterToSpawnPosition();
        }

        Debug.Log("Người chơi nhấn Continue!");

        waveManager.StartNextWave();
    }

    private void HandleAllWavesCompleted()
    {
        Debug.Log("Hiển thị Victory Panel!");

        if (playerMovement != null)
            playerMovement.SetMovementEnabled(false);

        HideShopPanel();

        if (victoryPanel != null)
            victoryPanel.SetActive(true);
    }

    private void HideVictoryPanel()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }
}
