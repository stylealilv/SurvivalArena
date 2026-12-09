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

    // Lưu ngay bên cạnh file chạy của bản Build (xóa thư mục game = xóa sạch save cũ)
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

    public static bool HasSavedProgress
    {
        get
        {
            if (!File.Exists(SaveFilePath))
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
        Data.savedWave = Mathf.Max(1, waveNumber);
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
        Data.savedWave = Mathf.Max(1, waveNumber);
        Data.hasSavedRunState = true;
        Data.savedGold = Mathf.Max(0, gold);
        Data.savedLevel = Mathf.Max(1, level);
        Data.savedCurrentExp = Mathf.Max(0, currentExp);

        if (GameSession.Instance != null && GameSession.Instance.SelectedCharacter != null)
        {
            Data.savedCharacterName = GameSession.Instance.SelectedCharacter.characterName;
        }

        cachedSavedItems.Clear();
        Data.savedItemNames.Clear();

        if (ownedItems != null)
        {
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

        Debug.Log(
            $"[GameSaveSystem] Đã lưu thành công vào {SaveFilePath}: Wave {Data.savedWave} | " +
            $"Lv.{Data.savedLevel} | EXP: {Data.savedCurrentExp} | " +
            $"Gold: {Data.savedGold} | Items: {Data.savedItemNames.Count}"
        );
    }

    public static string[] GetSavedItemAssetNames()
    {
        if (Data.savedItemNames == null || Data.savedItemNames.Count == 0)
            return Array.Empty<string>();

        return Data.savedItemNames.ToArray();
    }

    public static void ClearProgress()
    {
        cachedData = new RunSaveData();
        cachedSavedItems.Clear();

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

        Debug.Log("[GameSaveSystem] Đã xóa file save.");
    }

    // Giữ lại 2 hàm này để tương thích nếu có script khác gọi tới
    public static void SetPendingWave(int waveNumber)
    {
        if (waveNumber <= 1)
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