using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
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
        if (!startFirstWaveOnPlay)
            return;

        int waveToStart = GameSaveSystem.ConsumePendingWave();
        StartWaveAt(waveToStart);

        // Khôi phục lại Gold, Level/EXP và Items nếu đang Resume từ Main Menu
        StartCoroutine(RestoreSavedRunStateIfNeeded(waveToStart));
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

    public void StartFirstWave()
    {
        StartWaveAt(1);
    }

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

        Debug.Log($"Bắt đầu Wave {CurrentWaveNumber} | Enemy HP x{CurrentEnemyHPMultiplier:F2}");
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

    private IEnumerator RestoreSavedRunStateIfNeeded(int waveToStart)
    {
        yield return null;

        // Vào Wave 1 (chơi mới) -> xóa sạch dữ liệu lưu cũ
        if (waveToStart <= 1)
        {
            GameSaveSystem.ClearProgress();
            yield break;
        }

        if (!GameSaveSystem.HasSavedRunState)
            yield break;

        PlayerItemInventory itemInventory = FindFirstObjectByType<PlayerItemInventory>();
        PlayerResourceStorage resourceStorage = FindFirstObjectByType<PlayerResourceStorage>();

        float timeout = 2f;
        while (itemInventory == null && timeout > 0f)
        {
            timeout -= Time.unscaledDeltaTime;
            yield return null;
            itemInventory = FindFirstObjectByType<PlayerItemInventory>();
            resourceStorage = FindFirstObjectByType<PlayerResourceStorage>();
        }

        if (itemInventory == null)
            yield break;

        // 1. Khôi phục Level & EXP
        RestorePlayerLevelAndExp(
            itemInventory.gameObject,
            GameSaveSystem.SavedLevel,
            GameSaveSystem.SavedCurrentExp
        );

        // 2. Khôi phục toàn bộ Item đã mua / mở rương
        List<ItemData> itemsToRestore = GetItemsToRestore();
        foreach (ItemData item in itemsToRestore)
        {
            if (item != null)
                itemInventory.AddItem(item);
        }

        // 3. Khôi phục lượng Gold đã lưu
        if (resourceStorage != null)
        {
            int diff = GameSaveSystem.SavedGold - resourceStorage.CurrentGold;
            if (diff > 0)
                resourceStorage.AddGold(diff);
            else if (diff < 0)
                resourceStorage.SpendGold(-diff);
        }

        // 4. Hồi đầy máu theo MaxHP mới sau khi cộng lại Item & Level
        CharacterHealth health = itemInventory.GetComponent<CharacterHealth>();
        if (health != null)
        {
            var healMethod = typeof(CharacterHealth).GetMethod(
                "Heal",
                BindingFlags.Instance | BindingFlags.Public
            );
            healMethod?.Invoke(health, new object[] { 999999f });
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

    private void RestorePlayerLevelAndExp(GameObject playerObj, int targetLevel, int targetExp)
    {
        foreach (MonoBehaviour mb in playerObj.GetComponents<MonoBehaviour>())
        {
            if (mb == null) continue;
            var type = mb.GetType();

            var restoreMethod = type.GetMethod("RestoreProgress", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                             ?? type.GetMethod("SetLevel", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (restoreMethod != null)
            {
                var parameters = restoreMethod.GetParameters();
                if (parameters.Length == 2) { restoreMethod.Invoke(mb, new object[] { targetLevel, targetExp }); return; }
                if (parameters.Length == 1) { restoreMethod.Invoke(mb, new object[] { targetLevel }); return; }
            }

            var lvField = type.GetField("currentLevel", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                       ?? type.GetField("level", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (lvField != null && lvField.FieldType == typeof(int))
            {
                lvField.SetValue(mb, targetLevel);

                var expField = type.GetField("currentExp", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                            ?? type.GetField("currentEXP", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                expField?.SetValue(mb, targetExp);

                var updateStats = type.GetMethod("UpdateLevelStats", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                               ?? type.GetMethod("NotifyExpChanged", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                updateStats?.Invoke(mb, null);
                return;
            }
        }
    }
}