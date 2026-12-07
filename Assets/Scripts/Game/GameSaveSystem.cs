using System.Collections.Generic;
using UnityEngine;

public static class GameSaveSystem
{
    private const string SAVED_WAVE_KEY = "SavedWave";
    private const string PENDING_WAVE_KEY = "PendingWave";
    private const string HAS_SAVED_RUN_STATE_KEY = "HasSavedRunState";
    private const string SAVED_GOLD_KEY = "SavedGold";
    private const string SAVED_LEVEL_KEY = "SavedLevel";
    private const string SAVED_EXP_KEY = "SavedCurrentExp";
    private const string SAVED_ITEMS_KEY = "SavedItemNames";

    private static readonly List<ItemData> cachedSavedItems = new List<ItemData>();

    public static bool HasSavedProgress => PlayerPrefs.HasKey(SAVED_WAVE_KEY);
    public static int SavedWave => PlayerPrefs.GetInt(SAVED_WAVE_KEY, 1);

    public static bool HasSavedRunState => PlayerPrefs.GetInt(HAS_SAVED_RUN_STATE_KEY, 0) == 1;
    public static int SavedGold => PlayerPrefs.GetInt(SAVED_GOLD_KEY, 0);
    public static int SavedLevel => PlayerPrefs.GetInt(SAVED_LEVEL_KEY, 1);
    public static int SavedCurrentExp => PlayerPrefs.GetInt(SAVED_EXP_KEY, 0);
    public static IReadOnlyList<ItemData> SavedItems => cachedSavedItems;

    public static void SaveWave(int waveNumber)
    {
        waveNumber = Mathf.Max(1, waveNumber);

        PlayerPrefs.SetInt(SAVED_WAVE_KEY, waveNumber);
        PlayerPrefs.Save();

        Debug.Log($"Đã lưu tiến trình tại Wave {waveNumber}");
    }

    // Lưu toàn bộ tiến trình trận đấu (Wave + Gold + Level/EXP + Items)
    public static void SaveRunProgress(
        int waveNumber,
        int gold,
        int level,
        int currentExp,
        IReadOnlyList<OwnedItemInstance> ownedItems)
    {
        waveNumber = Mathf.Max(1, waveNumber);

        PlayerPrefs.SetInt(SAVED_WAVE_KEY, waveNumber);
        PlayerPrefs.SetInt(HAS_SAVED_RUN_STATE_KEY, 1);
        PlayerPrefs.SetInt(SAVED_GOLD_KEY, Mathf.Max(0, gold));
        PlayerPrefs.SetInt(SAVED_LEVEL_KEY, Mathf.Max(1, level));
        PlayerPrefs.SetInt(SAVED_EXP_KEY, Mathf.Max(0, currentExp));

        cachedSavedItems.Clear();
        List<string> itemNames = new List<string>();

        if (ownedItems != null)
        {
            foreach (OwnedItemInstance instance in ownedItems)
            {
                if (instance != null && instance.ItemData != null)
                {
                    cachedSavedItems.Add(instance.ItemData);
                    itemNames.Add(instance.ItemData.name);
                }
            }
        }

        PlayerPrefs.SetString(SAVED_ITEMS_KEY, string.Join("|", itemNames));
        PlayerPrefs.Save();

        Debug.Log($"Đã lưu toàn bộ tiến trình: Wave {waveNumber} | Gold: {gold} | Lv.{level} | Items: {cachedSavedItems.Count}");
    }

    public static string[] GetSavedItemAssetNames()
    {
        string raw = PlayerPrefs.GetString(SAVED_ITEMS_KEY, "");
        if (string.IsNullOrEmpty(raw))
            return System.Array.Empty<string>();

        return raw.Split('|');
    }

    public static void ClearProgress()
    {
        PlayerPrefs.DeleteKey(SAVED_WAVE_KEY);
        PlayerPrefs.DeleteKey(PENDING_WAVE_KEY);
        PlayerPrefs.DeleteKey(HAS_SAVED_RUN_STATE_KEY);
        PlayerPrefs.DeleteKey(SAVED_GOLD_KEY);
        PlayerPrefs.DeleteKey(SAVED_LEVEL_KEY);
        PlayerPrefs.DeleteKey(SAVED_EXP_KEY);
        PlayerPrefs.DeleteKey(SAVED_ITEMS_KEY);
        PlayerPrefs.Save();

        cachedSavedItems.Clear();

        Debug.Log("Đã xóa tiến trình cũ.");
    }

    public static void SetPendingWave(int waveNumber)
    {
        waveNumber = Mathf.Max(1, waveNumber);

        PlayerPrefs.SetInt(PENDING_WAVE_KEY, waveNumber);
        PlayerPrefs.Save();
    }

    public static int ConsumePendingWave()
    {
        int waveNumber = PlayerPrefs.GetInt(PENDING_WAVE_KEY, 1);

        PlayerPrefs.DeleteKey(PENDING_WAVE_KEY);
        PlayerPrefs.Save();

        return Mathf.Max(1, waveNumber);
    }
}