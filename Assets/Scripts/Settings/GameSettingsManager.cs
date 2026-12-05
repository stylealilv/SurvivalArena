using UnityEngine;
using System;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameSettingsManager : MonoBehaviour
{
    public static GameSettingsManager Instance { get; private set; }

    private const string SCREEN_SHAKE_KEY = "ScreenShake";
    private const string FULLSCREEN_KEY = "Fullscreen";

    private const int WINDOW_WIDTH = 1280;
    private const int WINDOW_HEIGHT = 720;
    private const float TARGET_ASPECT = 16f / 9f;

    [Header("Display Scaling")]
    [SerializeField] private bool keepTargetAspectRatio = true;

    public bool ScreenShakeEnabled { get; private set; }
    public bool FullscreenEnabled { get; private set; }

    public event Action OnSettingsChanged;

    private int lastScreenWidth;
    private int lastScreenHeight;
    private Coroutine displayRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
        LoadSettings();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void Update()
    {
        // Khi người chơi kéo giãn cửa sổ trên bản Build Windows, tự động cập nhật lại tỷ lệ Camera
        if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
        {
            UpdateCameraViewport();
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateCameraViewport();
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
        if (displayRoutine != null)
        {
            StopCoroutine(displayRoutine);
        }

        displayRoutine = StartCoroutine(ApplyDisplayRoutine());
    }

    private IEnumerator ApplyDisplayRoutine()
    {
        if (FullscreenEnabled)
        {
            int targetW = Display.main.systemWidth > 0 ? Display.main.systemWidth : 1920;
            int targetH = Display.main.systemHeight > 0 ? Display.main.systemHeight : 1080;

            Screen.SetResolution(
                targetW,
                targetH,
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

        // Chờ 1 frame để Windows hoàn tất đổi kích thước cửa sổ trên bản Build .exe
        yield return null;

        // Ép cập nhật lại toàn bộ Canvas và Camera sau khi cửa sổ đã đổi xong kích thước thật
        Canvas.ForceUpdateCanvases();
        UpdateCameraViewport();
        displayRoutine = null;
    }

    private void UpdateCameraViewport()
    {
        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;

        Camera cam = Camera.main;
        if (cam == null) return;

        if (!keepTargetAspectRatio || Screen.width <= 0 || Screen.height <= 0)
        {
            cam.rect = new Rect(0f, 0f, 1f, 1f);
            return;
        }

        float windowAspect = (float)Screen.width / Screen.height;
        float scaleHeight = windowAspect / TARGET_ASPECT;

        if (scaleHeight < 1f)
        {
            Rect rect = cam.rect;
            rect.width = 1f;
            rect.height = scaleHeight;
            rect.x = 0f;
            rect.y = (1f - scaleHeight) / 2f;
            cam.rect = rect;
        }
        else
        {
            float scaleWidth = 1f / scaleHeight;
            Rect rect = cam.rect;
            rect.width = scaleWidth;
            rect.height = 1f;
            rect.x = (1f - scaleWidth) / 2f;
            rect.y = 0f;
            cam.rect = rect;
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