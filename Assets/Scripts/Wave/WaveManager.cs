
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

    // Public Properties
    public int CurrentWaveNumber => currentWaveIndex + 1;

    public float RemainingTime => remainingTime;

    public WaveState CurrentState => currentState;

    public WaveData CurrentWaveData
    {
        get
        {
            if (currentWaveIndex < 0 ||
                currentWaveIndex >= waveList.Count)
            {
                return null;
            }

            return waveList[currentWaveIndex];
        }
    }

    // Events
    public event Action<WaveData, int> OnWaveStarted;

    public event Action<float> OnWaveTimerUpdated;

    public event Action<int> OnWaveEnded;

    public event Action<int> OnShopStarted;

    public event Action OnAllWavesCompleted;

    private void Start()
    {
        if (startFirstWaveOnPlay)
        {
            StartFirstWave();
        }
    }

    private void Update()
    {
        if (currentState != WaveState.Combat)
            return;

        UpdateWaveTimer();
    }

    // =========================================
    // WAVE TIMER
    // =========================================

    private void UpdateWaveTimer()
    {
        remainingTime -= Time.deltaTime;

        remainingTime = Mathf.Max(0f, remainingTime);

        OnWaveTimerUpdated?.Invoke(remainingTime);

        if (remainingTime <= 0f)
        {
            EndCurrentWave();
        }
    }

    // =========================================
    // START WAVE
    // =========================================

    public void StartFirstWave()
    {
        if (currentState != WaveState.Idle)
        {
            Debug.LogWarning(
                "Không thể bắt đầu Wave đầu tiên!"
            );

            return;
        }

        if (waveList == null || waveList.Count == 0)
        {
            Debug.LogError("Wave List đang trống!", this);
            return;
        }

        currentWaveIndex = 0;

        StartCurrentWave();
    }

    public void StartNextWave()
    {
        if (currentState != WaveState.Shop)
        {
            Debug.LogWarning(
                "Chỉ có thể bắt đầu Wave tiếp theo từ Shop!"
            );

            return;
        }

        if (currentWaveIndex + 1 >= waveList.Count)
        {
            CompleteAllWaves();
            return;
        }

        currentWaveIndex++;

        StartCurrentWave();
    }

    private void StartCurrentWave()
    {
        WaveData data = CurrentWaveData;

        if (data == null)
        {
            Debug.LogError(
                "WaveData chưa được gán hoặc không hợp lệ!",
                this
            );

            return;
        }

        if (data.waveDuration <= 0f)
        {
            Debug.LogError(
                "Wave Duration phải lớn hơn 0!",
                this
            );

            return;
        }

        if (data.spawnInterval <= 0f)
        {
            Debug.LogError(
                "Spawn Interval phải lớn hơn 0!",
                this
            );

            return;
        }

        remainingTime = data.waveDuration;

        currentState = WaveState.Combat;

        Debug.Log(
            $"Bắt đầu Wave {CurrentWaveNumber} - " +
            $"Thời gian: {remainingTime}s"
        );

        OnWaveTimerUpdated?.Invoke(remainingTime);

        OnWaveStarted?.Invoke(data, CurrentWaveNumber);
    }

    // =========================================
    // END WAVE
    // =========================================

    private void EndCurrentWave()
    {
        if (currentState != WaveState.Combat)
            return;

        // Chuyển sang trạng thái xử lý kết thúc Wave.
        currentState = WaveState.WaveEndProcessing;

        remainingTime = 0f;

        Debug.Log(
            $"Wave {CurrentWaveNumber} đã kết thúc! " +
            "Bắt đầu xử lý cuối Wave."
        );

        OnWaveTimerUpdated?.Invoke(remainingTime);

        // Thông báo cho EnemySpawnManager dừng Spawn
        // và xóa toàn bộ Enemy còn sống.
        OnWaveEnded?.Invoke(CurrentWaveNumber);
    }

    // =========================================
    // COMPLETE WAVE END PROCESSING
    // =========================================

    public void CompleteWaveEndProcessing()
    {
        if (currentState != WaveState.WaveEndProcessing)
        {
            Debug.LogWarning(
                "Không thể hoàn tất xử lý cuối Wave " +
                "vì Wave hiện tại không ở trạng thái WaveEndProcessing!",
                this
            );

            return;
        }

        currentState = WaveState.Shop;

        Debug.Log(
            $"Đã hoàn tất xử lý Wave {CurrentWaveNumber}. " +
            "Chuyển sang Shop."
        );

        OnShopStarted?.Invoke(CurrentWaveNumber);
    }

    // =========================================
    // COMPLETE ALL WAVES
    // =========================================

    private void CompleteAllWaves()
    {
        currentState = WaveState.AllWavesCompleted;

        Debug.Log("Đã hoàn thành tất cả các Wave!");

        OnAllWavesCompleted?.Invoke();
    }
}
