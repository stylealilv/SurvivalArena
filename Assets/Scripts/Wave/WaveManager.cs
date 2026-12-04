
using System;
using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public enum WaveState
    {
        Idle,
        Combat,
        WaveEndProcessing,
        Shop,
        AllWavesCompleted
    }

    [Header("Wave Settings")]
    [SerializeField]
    private List<WaveData> waveList = new List<WaveData>();

    [SerializeField]
    private bool startFirstWaveOnPlay = true;

    private int currentWaveIndex = -1;
    private float remainingTime;

    private WaveState currentState = WaveState.Idle;

    public int CurrentWaveNumber => currentWaveIndex + 1;
    public float RemainingTime => remainingTime;
    public WaveState CurrentState => currentState;

    public bool HasNextWave =>
        waveList != null &&
        currentWaveIndex >= 0 &&
        currentWaveIndex < waveList.Count - 1;

    public bool IsLastWave =>
        waveList != null &&
        currentWaveIndex >= 0 &&
        currentWaveIndex == waveList.Count - 1;

    public WaveData CurrentWaveData
    {
        get
        {
            if (waveList == null ||
                currentWaveIndex < 0 ||
                currentWaveIndex >= waveList.Count)
            {
                return null;
            }

            return waveList[currentWaveIndex];
        }
    }

    public event Action<WaveData, int> OnWaveStarted;
    public event Action<float> OnWaveTimerUpdated;
    public event Action<int> OnWaveEnded;
    public event Action<int> OnShopStarted;
    public event Action OnAllWavesCompleted;

    private void Start()
    {
        if (!startFirstWaveOnPlay)
            return;

        // Đọc Wave được chọn từ Main Menu.
        int waveToStart = GameSaveSystem.ConsumePendingWave();

        StartWaveAt(waveToStart);
    }

    private void Update()
    {
        if (currentState != WaveState.Combat)
            return;

        UpdateWaveTimer();
    }

    private void UpdateWaveTimer()
    {
        remainingTime -= Time.deltaTime;
        remainingTime = Mathf.Max(0f, remainingTime);

        OnWaveTimerUpdated?.Invoke(remainingTime);

        if (remainingTime <= 0f)
            EndCurrentWave();
    }

    // Bắt đầu từ Wave 1.
    public void StartFirstWave()
    {
        StartWaveAt(1);
    }

    // Bắt đầu từ Wave được chỉ định.
    public void StartWaveAt(int waveNumber)
    {
        if (currentState != WaveState.Idle)
        {
            Debug.LogWarning(
                "Không thể bắt đầu Wave vì game không ở trạng thái Idle.",
                this
            );

            return;
        }

        if (waveList == null || waveList.Count == 0)
        {
            Debug.LogError(
                "WaveList chưa có dữ liệu!",
                this
            );

            return;
        }

        // Giới hạn Wave trong phạm vi WaveList.
        waveNumber = Mathf.Clamp(
            waveNumber,
            1,
            waveList.Count
        );

        currentWaveIndex = waveNumber - 1;

        StartCurrentWave();
    }

    public void StartNextWave()
    {
        if (currentState != WaveState.Shop)
            return;

        if (!HasNextWave)
            return;

        currentWaveIndex++;

        StartCurrentWave();
    }

    private void StartCurrentWave()
    {
        WaveData data = CurrentWaveData;

        if (data == null)
        {
            Debug.LogError(
                "WaveData không hợp lệ!",
                this
            );

            return;
        }

        if (data.waveDuration <= 0f)
        {
            Debug.LogError(
                $"Wave {CurrentWaveNumber} có waveDuration không hợp lệ!",
                this
            );

            return;
        }

        if (data.spawnInterval <= 0f)
        {
            Debug.LogError(
                $"Wave {CurrentWaveNumber} có spawnInterval không hợp lệ!",
                this
            );

            return;
        }

        remainingTime = data.waveDuration;
        currentState = WaveState.Combat;

        OnWaveTimerUpdated?.Invoke(remainingTime);
        OnWaveStarted?.Invoke(data, CurrentWaveNumber);

        Debug.Log($"Bắt đầu Wave {CurrentWaveNumber}");
    }

    private void EndCurrentWave()
    {
        if (currentState != WaveState.Combat)
            return;

        currentState = WaveState.WaveEndProcessing;
        remainingTime = 0f;

        OnWaveTimerUpdated?.Invoke(remainingTime);
        OnWaveEnded?.Invoke(CurrentWaveNumber);
    }

    public void CompleteWaveEndProcessing()
    {
        if (currentState != WaveState.WaveEndProcessing)
            return;

        if (!HasNextWave)
        {
            CompleteAllWaves();
            return;
        }

        currentState = WaveState.Shop;

        OnShopStarted?.Invoke(CurrentWaveNumber);
    }

    private void CompleteAllWaves()
    {
        if (currentState == WaveState.AllWavesCompleted)
            return;

        currentState = WaveState.AllWavesCompleted;
        remainingTime = 0f;

        OnAllWavesCompleted?.Invoke();
    }
}
