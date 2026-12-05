using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class MainMenuExitButton : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(OnExitClicked);
    }

    private void OnExitClicked()
    {
        if (GameSettingsManager.Instance != null)
        {
            GameSettingsManager.Instance.QuitGame();
        }
        else
        {
#if UNITY_EDITOR
            Debug.Log("Đã tắt game");
#else
            Application.Quit();
#endif
        }
    }
}