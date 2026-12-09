using System;
using System.Collections;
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

    [Header("Enemy Scaling Mode")]
    [Tooltip("Bật = Lấy hệ số HP cố định khai báo trong từng WaveData. Tắt = Tự tăng theo hpGrowthPerWave.")]
    [SerializeField]
    private bool useFixedWaveMultiplier = true;

    [Tooltip("Tỷ lệ tăng thêm HP mỗi wave nếu tắt chế độ cố định (vd: 0.15 = +15% mỗi wave)")]
    [SerializeField]
    private float hpGrowthPerWave = 0.15f;

    [Header("Save & Restore")]
    [SerializeField]
    private ItemDatabase itemDatabase;

    private int currentWaveIndex = -1;
    private float remainingTime;

    private WaveState currentState = WaveState.Idle;
    private bool isRunFinished = false;
    private bool isReadyToSave = false;
    private bool isEventSubscribed = false;

    private PlayerResourceStorage cachedResourceStorage;
    private PlayerItemInventory cachedItemInventory;
    private CharacterStats cachedCharacterStats;
    private CharacterHealth cachedCharacterHealth;

    public int CurrentWaveNumber => currentWaveIndex + 1;
    public float RemainingTime => remainingTime;
    public WaveState CurrentState => currentState;

    public float CurrentEnemyHPMultiplier
    {
        get
        {
            if (useFixedWaveMultiplier && CurrentWaveData != null)
            {
                return Mathf.Max(0.1f, CurrentWaveData.enemyHPMultiplier);
            }

            return 1f + Mathf.Max(0, CurrentWaveNumber - 1) * hpGrowthPerWave;
        }
    }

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
        isRunFinished = false;
        isReadyToSave = false;

        if (!startFirstWaveOnPlay)
            return;

        GameSaveSystem.ForceReloadFromDisk();
        int waveToStart = GameSaveSystem.HasSavedProgress ? GameSaveSystem.SavedWave : 1;

        // Nếu bắt đầu mới từ Wave 1, mở khóa hệ thống lưu trữ
        if (waveToStart <= 1 && !GameSaveSystem.HasSavedProgress)
        {
            GameSaveSystem.BeginNewRun();
        }

        StartWaveAt(waveToStart);
        StartCoroutine(InitializeOrRestoreRunRoutine(waveToStart));
    }

    private void Update()
    {
        // Update: Dự phòng kiểm tra máu nhân vật trực tiếp để xóa save ngay khoảnh khắc chết
        if (!isRunFinished && cachedCharacterHealth != null && cachedCharacterHealth.IsDead)
        {
            MarkRunFinished();
            return;
        }

        if (currentState != WaveState.Combat)
            return;

        UpdateWaveTimer();
    }

    private void OnDestroy()
    {
        UnsubscribeSaveEvents();
    }

    private void CachePlayerComponentsIfNeeded()
    {
        if (cachedResourceStorage == null)
            cachedResourceStorage = FindAnyObjectByType<PlayerResourceStorage>();

        if (cachedItemInventory == null)
            cachedItemInventory = FindAnyObjectByType<PlayerItemInventory>();

        if (cachedCharacterStats == null)
            cachedCharacterStats = FindAnyObjectByType<CharacterStats>();

        if (cachedCharacterHealth == null)
            cachedCharacterHealth = FindAnyObjectByType<CharacterHealth>();

        SubscribeSaveEventsIfReady();
    }

    private void SubscribeSaveEventsIfReady()
    {
        if (isEventSubscribed)
            return;

        if (cachedResourceStorage == null && cachedCharacterStats == null && cachedItemInventory == null)
            return;

        // Update: Chỉ lưu tức thì khi mua đồ / tiêu vàng trong Shop (KHÔNG lưu giữa trận Combat)
        if (cachedResourceStorage != null)
        {
            cachedResourceStorage.OnGoldChanged += HandleShopSaveTrigger;
        }

        if (cachedItemInventory != null)
        {
            cachedItemInventory.OnInventoryChanged += HandleShopInventorySaveTrigger;
        }

        if (cachedCharacterHealth != null)
        {
            cachedCharacterHealth.OnDied += MarkRunFinished;
        }

        isEventSubscribed = true;
    }

    private void UnsubscribeSaveEvents()
    {
        if (!isEventSubscribed)
            return;

        if (cachedResourceStorage != null)
        {
            cachedResourceStorage.OnGoldChanged -= HandleShopSaveTrigger;
        }

        if (cachedItemInventory != null)
        {
            cachedItemInventory.OnInventoryChanged -= HandleShopInventorySaveTrigger;
        }

        if (cachedCharacterHealth != null)
        {
            cachedCharacterHealth.OnDied -= MarkRunFinished;
        }

        isEventSubscribed = false;
    }

    private void HandleShopSaveTrigger(int _)
    {
        if (currentState == WaveState.Shop)
        {
            SaveCurrentRunSnapshot();
        }
    }

    private void HandleShopInventorySaveTrigger()
    {
        if (currentState == WaveState.Shop)
        {
            SaveCurrentRunSnapshot();
        }
    }

    private void UpdateWaveTimer()
    {
        remainingTime -= Time.deltaTime;
        remainingTime = Mathf.Max(0f, remainingTime);

        OnWaveTimerUpdated?.Invoke(remainingTime);

        if (remainingTime <= 0f)
            EndCurrentWave();
    }

    public void StartFirstWave()
    {
        int waveToStart = GameSaveSystem.HasSavedProgress ? GameSaveSystem.SavedWave : 1;
        StartWaveAt(waveToStart);
    }

    public void StartWaveAt(int waveNumber)
    {
        if (waveNumber <= 1 && GameSaveSystem.HasSavedProgress && GameSaveSystem.SavedWave > 1)
        {
            waveNumber = GameSaveSystem.SavedWave;
        }

        if (currentState != WaveState.Idle)
            return;

        if (waveList == null || waveList.Count == 0)
        {
            Debug.LogError("WaveList chưa có dữ liệu!", this);
            return;
        }

        waveNumber = Mathf.Clamp(waveNumber, 1, waveList.Count);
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

        // Update: Lưu Checkpoint ngay tại thời điểm bắt đầu Wave mới (vàng/stats/items đầu Wave)
        if (isReadyToSave)
        {
            SaveCurrentRunSnapshot();
        }
    }

    private void StartCurrentWave()
    {
        WaveData data = CurrentWaveData;

        if (data == null)
        {
            Debug.LogError("WaveData không hợp lệ!", this);
            return;
        }

        if (data.waveDuration <= 0f)
        {
            Debug.LogError($"Wave {CurrentWaveNumber} có waveDuration không hợp lệ!", this);
            return;
        }

        if ((data.spawnEntries == null || data.spawnEntries.Count == 0) && !data.hasBoss)
        {
            Debug.LogError($"Wave {CurrentWaveNumber} chưa có Enemy nào trong spawnEntries!", this);
            return;
        }

        remainingTime = data.waveDuration;
        currentState = WaveState.Combat;

        OnWaveTimerUpdated?.Invoke(remainingTime);
        OnWaveStarted?.Invoke(data, CurrentWaveNumber);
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

        // Update: Lưu Checkpoint khi vừa hoàn thành Wave và mở Shop
        if (isReadyToSave)
        {
            SaveCurrentRunSnapshot();
        }
    }

    private void CompleteAllWaves()
    {
        if (currentState == WaveState.AllWavesCompleted)
            return;

        currentState = WaveState.AllWavesCompleted;
        remainingTime = 0f;

        MarkRunFinished();

        OnAllWavesCompleted?.Invoke();
    }

    public void MarkRunFinished()
    {
        isRunFinished = true;
        isReadyToSave = false;
        GameSaveSystem.ClearProgress();
    }

    public void SaveCurrentRunSnapshot()
    {
        if (!isReadyToSave || isRunFinished || CurrentWaveNumber < 1)
            return;

        if (cachedCharacterHealth != null && cachedCharacterHealth.IsDead)
        {
            MarkRunFinished();
            return;
        }

        CachePlayerComponentsIfNeeded();

        if (cachedResourceStorage == null && cachedCharacterStats == null && cachedItemInventory == null)
            return;

        int currentGold = cachedResourceStorage != null ? cachedResourceStorage.CurrentGold : GameSaveSystem.SavedGold;
        int currentExp = cachedResourceStorage != null ? cachedResourceStorage.CurrentExperience : GameSaveSystem.SavedCurrentExp;
        int currentLevel = cachedCharacterStats != null ? cachedCharacterStats.CurrentLevel : GameSaveSystem.SavedLevel;
        IReadOnlyList<OwnedItemInstance> ownedItems = cachedItemInventory != null ? cachedItemInventory.OwnedItems : null;

        GameSaveSystem.SaveRunProgress(
            CurrentWaveNumber,
            currentGold,
            currentLevel,
            currentExp,
            ownedItems
        );
    }

    private IEnumerator InitializeOrRestoreRunRoutine(int waveToStart)
    {
        yield return null;

        CachePlayerComponentsIfNeeded();

        float timeout = 2f;
        while ((cachedItemInventory == null || cachedCharacterStats == null || cachedResourceStorage == null) && timeout > 0f)
        {
            timeout -= Time.unscaledDeltaTime;
            yield return null;
            CachePlayerComponentsIfNeeded();
        }

        if (GameSaveSystem.HasSavedRunState && cachedItemInventory != null && cachedCharacterStats != null)
        {
            ExperienceLevelSystem expSystem = FindAnyObjectByType<ExperienceLevelSystem>();
            bool wasExpSystemEnabled = expSystem != null && expSystem.enabled;
            if (expSystem != null)
                expSystem.enabled = false;

            // 1. Khôi phục Level nhân vật
            int targetLevel = Mathf.Max(1, GameSaveSystem.SavedLevel);
            while (cachedCharacterStats.CurrentLevel < targetLevel)
            {
                cachedCharacterStats.ApplyLevelGrowth();
            }

            // 2. Khôi phục toàn bộ Item đã mua / mở rương
            if (cachedItemInventory.OwnedItems == null || cachedItemInventory.OwnedItems.Count == 0)
            {
                List<ItemData> itemsToRestore = GetItemsToRestore();
                foreach (ItemData item in itemsToRestore)
                {
                    if (item != null)
                    {
                        cachedItemInventory.AddItem(item);
                    }
                }
            }

            // 3. Khôi phục Gold & EXP đầu Wave
            if (cachedResourceStorage != null)
            {
                int goldDiff = GameSaveSystem.SavedGold - cachedResourceStorage.CurrentGold;
                if (goldDiff > 0)
                    cachedResourceStorage.AddGold(goldDiff);
                else if (goldDiff < 0)
                    cachedResourceStorage.SpendGold(-goldDiff);

                int expDiff = GameSaveSystem.SavedCurrentExp - cachedResourceStorage.CurrentExperience;
                if (expDiff > 0)
                    cachedResourceStorage.AddExperience(expDiff);
                else if (expDiff < 0)
                    cachedResourceStorage.SpendExperience(-expDiff);
            }

            // 4. Đồng bộ lại MaxHP sau khi cộng Item & Level
            CharacterHealth health = cachedItemInventory.GetComponent<CharacterHealth>();
            if (health != null)
            {
                health.SetMaxHP(cachedCharacterStats.MaxHP);
            }

            yield return null;

            if (expSystem != null && wasExpSystemEnabled)
            {
                expSystem.enabled = true;
            }
        }

        if (CurrentWaveData != null)
        {
            OnWaveTimerUpdated?.Invoke(remainingTime);
            OnWaveStarted?.Invoke(CurrentWaveData, CurrentWaveNumber);
        }

        // Lưu Checkpoint ban đầu của Wave hiện tại (nếu chưa có save hoặc vừa load vào đầu Wave)
        isReadyToSave = true;
        if (!GameSaveSystem.HasSavedRunState)
        {
            SaveCurrentRunSnapshot();
        }
    }

    private List<ItemData> GetItemsToRestore()
    {
        List<ItemData> result = new List<ItemData>();

        if (GameSaveSystem.SavedItems != null && GameSaveSystem.SavedItems.Count > 0)
        {
            result.AddRange(GameSaveSystem.SavedItems);
            return result;
        }

        if (itemDatabase != null)
        {
            foreach (string assetName in GameSaveSystem.GetSavedItemAssetNames())
            {
                if (string.IsNullOrEmpty(assetName)) continue;

                foreach (ItemData item in itemDatabase.AllItems)
                {
                    if (item != null && item.name == assetName)
                    {
                        result.Add(item);
                        break;
                    }
                }
            }
        }

        return result;
    }
}