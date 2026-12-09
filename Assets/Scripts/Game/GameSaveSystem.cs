using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class GameSaveSystem
{
    [Serializable]
    private class RunSaveData
    {
        public int savedWave = 1;
        public bool hasSavedRunState = false;
        public int savedGold = 0;
        public int savedLevel = 1;
        public int savedCurrentExp = 0;
        public List<string> savedItemNames = new List<string>();
        public string savedCharacterName = string.Empty;
    }

    private static readonly List<ItemData> cachedSavedItems = new List<ItemData>();
    private static RunSaveData cachedData;

    // Update: Cờ khóa cứng khi trận đấu đã kết thúc (Thua / Thắng), cấm mọi script ghi lại save
    private static bool isRunTerminated = false;

    private static string SaveFilePath
    {
        get
        {
#if UNITY_EDITOR
            return Path.Combine(Application.dataPath, "../EditorSaveData.json");
#else
            return Path.Combine(Application.dataPath, "RunSaveData.json");
#endif
        }
    }

    private static RunSaveData Data
    {
        get
        {
            if (cachedData == null)
            {
                LoadFromDisk();
            }
            return cachedData;
        }
    }

    public static void ForceReloadFromDisk()
    {
        cachedData = null;
        LoadFromDisk();
    }

    // Update: Gọi khi bắt đầu lượt chơi mới (Start Game / Play Again) để mở khóa lưu trữ
    public static void BeginNewRun()
    {
        isRunTerminated = false;
        cachedData = new RunSaveData();
        cachedSavedItems.Clear();
        DeleteSaveFile();
    }

    private static void LoadFromDisk()
    {
        try
        {
            if (File.Exists(SaveFilePath))
            {
                string json = File.ReadAllText(SaveFilePath);
                if (!string.IsNullOrEmpty(json))
                {
                    cachedData = JsonUtility.FromJson<RunSaveData>(json);
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[GameSaveSystem] Lỗi đọc file save: {e.Message}");
        }

        if (cachedData == null)
        {
            cachedData = new RunSaveData();
        }
    }

    private static void SaveToDisk()
    {
        if (isRunTerminated)
            return;

        try
        {
            string json = JsonUtility.ToJson(Data, true);
            File.WriteAllText(SaveFilePath, json);
        }
        catch (Exception e)
        {
            Debug.LogError($"[GameSaveSystem] Lỗi ghi file save: {e.Message}");
        }
    }

    private static void DeleteSaveFile()
    {
        try
        {
            if (File.Exists(SaveFilePath))
            {
                File.Delete(SaveFilePath);
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[GameSaveSystem] Không thể xóa file save: {e.Message}");
        }
    }

    public static bool HasSavedProgress
    {
        get
        {
            if (isRunTerminated || !File.Exists(SaveFilePath))
                return false;

            return Data.hasSavedRunState && Data.savedWave >= 1;
        }
    }

    public static int SavedWave => Mathf.Max(1, Data.savedWave);
    public static bool HasSavedRunState => HasSavedProgress;
    public static int SavedGold => Mathf.Max(0, Data.savedGold);
    public static int SavedLevel => Mathf.Max(1, Data.savedLevel);
    public static int SavedCurrentExp => Mathf.Max(0, Data.savedCurrentExp);
    public static IReadOnlyList<ItemData> SavedItems => cachedSavedItems;

    public static string GetSavedCharacterName()
    {
        return Data.savedCharacterName;
    }

    public static void SaveWave(int waveNumber)
    {
        if (isRunTerminated) return;

        Data.savedWave = Mathf.Max(Data.savedWave, Mathf.Max(1, waveNumber));
        Data.hasSavedRunState = true;
        SaveToDisk();
    }

    public static void SaveRunProgress(
        int waveNumber,
        int gold,
        int level,
        int currentExp,
        IReadOnlyList<OwnedItemInstance> ownedItems)
    {
        if (isRunTerminated) return;

        int safeWave = Mathf.Max(1, waveNumber);
        if (Data.hasSavedRunState && safeWave < Data.savedWave)
        {
            safeWave = Data.savedWave;
        }

        int safeLevel = Mathf.Max(1, level);
        if (Data.hasSavedRunState && safeLevel < Data.savedLevel)
        {
            safeLevel = Data.savedLevel;
        }

        Data.savedWave = safeWave;
        Data.hasSavedRunState = true;
        Data.savedGold = Mathf.Max(0, gold);
        Data.savedLevel = safeLevel;
        Data.savedCurrentExp = Mathf.Max(0, currentExp);

        if (GameSession.Instance != null && GameSession.Instance.SelectedCharacter != null)
        {
            Data.savedCharacterName = GameSession.Instance.SelectedCharacter.characterName;
        }

        if (ownedItems != null)
        {
            cachedSavedItems.Clear();
            Data.savedItemNames.Clear();

            foreach (OwnedItemInstance instance in ownedItems)
            {
                if (instance != null && instance.ItemData != null)
                {
                    cachedSavedItems.Add(instance.ItemData);
                    Data.savedItemNames.Add(instance.ItemData.name);
                }
            }
        }

        SaveToDisk();
    }

    public static string[] GetSavedItemAssetNames()
    {
        if (Data.savedItemNames == null || Data.savedItemNames.Count == 0)
            return Array.Empty<string>();

        return Data.savedItemNames.ToArray();
    }

    public static void ClearProgress()
    {
        isRunTerminated = true; // Update: Khóa cứng sau khi xóa để chống ghi đè lúc Alt+F4
        cachedData = new RunSaveData();
        cachedSavedItems.Clear();
        DeleteSaveFile();
    }

    public static void SetPendingWave(int waveNumber)
    {
        if (isRunTerminated || waveNumber <= 1)
            return;

        Data.savedWave = waveNumber;
        Data.hasSavedRunState = true;
        SaveToDisk();
    }

    public static int ConsumePendingWave()
    {
        return HasSavedProgress ? SavedWave : 1;
    }
}