
using UnityEngine;

public static class GameSaveSystem
{
    private const string SAVED_WAVE_KEY = "SavedWave";
    private const string PENDING_WAVE_KEY = "PendingWave";

    // Kiểm tra xem đã có tiến trình được lưu chưa.
    public static bool HasSavedProgress
    {
        get
        {
            return PlayerPrefs.HasKey(SAVED_WAVE_KEY);
        }
    }

    // Lấy Wave đã lưu.
    public static int SavedWave
    {
        get
        {
            return PlayerPrefs.GetInt(SAVED_WAVE_KEY, 1);
        }
    }

    // Lưu Wave hiện tại.
    public static void SaveWave(int waveNumber)
    {
        waveNumber = Mathf.Max(1, waveNumber);

        PlayerPrefs.SetInt(SAVED_WAVE_KEY, waveNumber);
        PlayerPrefs.Save();

        Debug.Log($"Đã lưu tiến trình tại Wave {waveNumber}");
    }

    // Xóa tiến trình cũ.
    public static void ClearProgress()
    {
        PlayerPrefs.DeleteKey(SAVED_WAVE_KEY);
        PlayerPrefs.DeleteKey(PENDING_WAVE_KEY);
        PlayerPrefs.Save();

        Debug.Log("Đã xóa tiến trình cũ.");
    }

    // Thiết lập Wave sẽ bắt đầu khi vào GameplayScene.
    public static void SetPendingWave(int waveNumber)
    {
        waveNumber = Mathf.Max(1, waveNumber);

        PlayerPrefs.SetInt(PENDING_WAVE_KEY, waveNumber);
        PlayerPrefs.Save();
    }

    // Đọc Wave cần bắt đầu và xóa yêu cầu chờ.
    public static int ConsumePendingWave()
    {
        int waveNumber = PlayerPrefs.GetInt(PENDING_WAVE_KEY, 1);

        PlayerPrefs.DeleteKey(PENDING_WAVE_KEY);
        PlayerPrefs.Save();

        return Mathf.Max(1, waveNumber);
    }
}
