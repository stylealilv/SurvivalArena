
using UnityEngine;
using Unity.Cinemachine;

public class PlayerCameraShake : MonoBehaviour
{
    [Header("Camera Shake")]
    [SerializeField] private CinemachineImpulseSource impulseSource;

    [SerializeField, Min(0f)]
    private float damageShakeForce = 0.7f;

    private void Awake()
    {
        if (impulseSource == null)
        {
            impulseSource = GetComponent<CinemachineImpulseSource>();
        }

        if (impulseSource == null)
        {
            Debug.LogError(
                "PlayerCameraShake: Không tìm thấy Cinemachine Impulse Source!",
                this
            );
        }
    }

    public void ShakeOnDamage()
    {
        if (GameSettingsManager.Instance == null)
        {
            Debug.LogWarning("Không tìm thấy GameSettingsManager!");
            return;
        }

        bool isEnabled = GameSettingsManager.Instance.ScreenShakeEnabled;

        Debug.Log("Screen Shake Enabled: " + isEnabled);

        if (!isEnabled)
        {
            return;
        }

        if (impulseSource == null)
        {
            return;
        }

        impulseSource.GenerateImpulseWithForce(damageShakeForce);
    }
}
