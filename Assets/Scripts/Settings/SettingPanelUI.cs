
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelUI : MonoBehaviour
{
    [Header("Settings Toggles")]
    [SerializeField] private Toggle screenShakeToggle;
    [SerializeField] private Toggle fullscreenToggle;

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;

    private void Start()
    {
        Debug.Log("SettingsPanelUI Start đã chạy!");

        if (GameSettingsManager.Instance == null)
        {
            Debug.LogError("Không tìm thấy GameSettingsManager!");
            return;
        }

        if (screenShakeToggle == null)
        {
            Debug.LogError("Chưa gán Screen Shake Toggle trong Inspector!");
            return;
        }

        if (fullscreenToggle == null)
        {
            Debug.LogError("Chưa gán Fullscreen Toggle trong Inspector!");
            return;
        }

        // Đồng bộ trạng thái Toggle với GameSettingsManager
        screenShakeToggle.SetIsOnWithoutNotify(
            GameSettingsManager.Instance.ScreenShakeEnabled
        );

        fullscreenToggle.SetIsOnWithoutNotify(
            GameSettingsManager.Instance.FullscreenEnabled
        );

        // Đăng ký sự kiện Toggle
        screenShakeToggle.onValueChanged.AddListener(
            OnScreenShakeToggleChanged
        );

        fullscreenToggle.onValueChanged.AddListener(
            OnFullscreenToggleChanged
        );

        Debug.Log("Đã đăng ký Listener cho các Toggle!");
    }

    private void OnScreenShakeToggleChanged(bool isEnabled)
    {
        Debug.Log("Screen Shake Toggle thay đổi: " + isEnabled);

        GameSettingsManager.Instance.SetScreenShake(isEnabled);
    }

    private void OnFullscreenToggleChanged(bool isEnabled)
    {
        Debug.Log("Fullscreen Toggle thay đổi: " + isEnabled);

        GameSettingsManager.Instance.SetFullscreen(isEnabled);
    }

    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        settingsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    private void OnDestroy()
    {
        if (GameSettingsManager.Instance != null)
        {
            if (screenShakeToggle != null)
            {
                screenShakeToggle.onValueChanged.RemoveListener(
                    OnScreenShakeToggleChanged
                );
            }

            if (fullscreenToggle != null)
            {
                fullscreenToggle.onValueChanged.RemoveListener(
                    OnFullscreenToggleChanged
                );
            }
        }
    }
}
