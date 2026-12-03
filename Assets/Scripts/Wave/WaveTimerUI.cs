
using TMPro;
using UnityEngine;

public class WaveTimerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaveManager waveManager;

    [Header("UI References")]
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text statusText;

    private void Awake()
    {
        if (statusText != null)
            statusText.text = "";
    }

    private void OnEnable()
    {
        if (waveManager == null)
            waveManager = FindFirstObjectByType<WaveManager>();

        if (waveManager == null)
        {
            Debug.LogError("Không tìm thấy WaveManager!", this);
            return;
        }

        waveManager.OnWaveStarted += HandleWaveStarted;
        waveManager.OnWaveTimerUpdated += HandleTimerUpdated;
        waveManager.OnWaveEnded += HandleWaveEnded;
        waveManager.OnShopStarted += HandleShopStarted;
        waveManager.OnAllWavesCompleted += HandleAllWavesCompleted;

        // Cập nhật UI nếu Wave đã bắt đầu trước khi UI được bật.
        if (waveManager.CurrentState == WaveManager.WaveState.Combat)
        {
            HandleWaveStarted(
                waveManager.CurrentWaveData,
                waveManager.CurrentWaveNumber
            );

            HandleTimerUpdated(waveManager.RemainingTime);
        }
        else if (waveManager.CurrentState == WaveManager.WaveState.WaveEndProcessing)
        {
            HandleWaveEnded(waveManager.CurrentWaveNumber);
        }
        else if (waveManager.CurrentState == WaveManager.WaveState.Shop)
        {
            HandleShopStarted(waveManager.CurrentWaveNumber);
        }
        else if (waveManager.CurrentState == WaveManager.WaveState.AllWavesCompleted)
        {
            HandleAllWavesCompleted();
        }
    }

    private void OnDisable()
    {
        if (waveManager == null)
            return;

        waveManager.OnWaveStarted -= HandleWaveStarted;
        waveManager.OnWaveTimerUpdated -= HandleTimerUpdated;
        waveManager.OnWaveEnded -= HandleWaveEnded;
        waveManager.OnShopStarted -= HandleShopStarted;
        waveManager.OnAllWavesCompleted -= HandleAllWavesCompleted;
    }

    private void HandleWaveStarted(WaveData data, int waveNumber)
    {
        if (waveText != null)
            waveText.text = $"WAVE {waveNumber}";

        if (statusText != null)
            statusText.text = "SURVIVE!";

        if (data != null)
            HandleTimerUpdated(data.waveDuration);
    }

    private void HandleTimerUpdated(float remainingTime)
    {
        remainingTime = Mathf.Max(0f, remainingTime);

        int totalSeconds = Mathf.CeilToInt(remainingTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        if (timerText != null)
            timerText.text = $"{minutes:00}:{seconds:00}";
    }

    private void HandleWaveEnded(int waveNumber)
    {
        if (waveText != null)
            waveText.text = $"WAVE {waveNumber}";

        if (timerText != null)
            timerText.text = "00:00";

        if (statusText != null)
            statusText.text = "WAVE COMPLETE!";
    }

    private void HandleShopStarted(int waveNumber)
    {
        if (statusText != null)
            statusText.text = "SHOP PHASE";
    }

    private void HandleAllWavesCompleted()
    {
        if (statusText != null)
            statusText.text = "ALL WAVES COMPLETED!";
    }
}
