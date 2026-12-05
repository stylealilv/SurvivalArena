
using UnityEngine;
using System;

public class GameSettingsManager : MonoBehaviour
{
    public static GameSettingsManager Instance { get; private set; }

    private const string SCREEN_SHAKE_KEY = "ScreenShake";
    private const string FULLSCREEN_KEY = "Fullscreen";

    private const int WINDOW_WIDTH = 1280;
    private const int WINDOW_HEIGHT = 720;

    public bool ScreenShakeEnabled { get; private set; }
    public bool FullscreenEnabled { get; private set; }

    public event Action OnSettingsChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadSettings();
    }

    private void LoadSettings()
    {
        ScreenShakeEnabled =
            PlayerPrefs.GetInt(SCREEN_SHAKE_KEY, 1) == 1;

        FullscreenEnabled =
            PlayerPrefs.GetInt(FULLSCREEN_KEY, 1) == 1;

        ApplyDisplaySettings();
    }

    public void SetScreenShake(bool isEnabled)
    {
        ScreenShakeEnabled = isEnabled;

        PlayerPrefs.SetInt(
            SCREEN_SHAKE_KEY,
            isEnabled ? 1 : 0
        );

        PlayerPrefs.Save();

        OnSettingsChanged?.Invoke();
    }

    public void SetFullscreen(bool isEnabled)
    {
        FullscreenEnabled = isEnabled;

        PlayerPrefs.SetInt(
            FULLSCREEN_KEY,
            isEnabled ? 1 : 0
        );

        PlayerPrefs.Save();

        ApplyDisplaySettings();

        OnSettingsChanged?.Invoke();
    }

    private void ApplyDisplaySettings()
    {
        if (FullscreenEnabled)
        {
            Screen.SetResolution(
                Display.main.systemWidth,
                Display.main.systemHeight,
                FullScreenMode.FullScreenWindow
            );
        }
        else
        {
            Screen.SetResolution(
                WINDOW_WIDTH,
                WINDOW_HEIGHT,
                FullScreenMode.Windowed
            );
        }
    }

    // Thoát game
    public void QuitGame()
    {
#if UNITY_EDITOR
        Debug.Log("Đã tắt game");
#else
        Application.Quit();
#endif
    }
}
