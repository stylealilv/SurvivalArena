
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarHUD : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image healthBarFill;

    [Header("Player Search Settings")]
    [SerializeField] private float searchInterval = 0.5f;

    private CharacterHealth characterHealth;

    private Coroutine searchCoroutine;

    private void OnEnable()
    {
        searchCoroutine = StartCoroutine(FindPlayerRoutine());
    }

    private void OnDisable()
    {
        if (searchCoroutine != null)
        {
            StopCoroutine(searchCoroutine);
            searchCoroutine = null;
        }

        UnbindPlayer();
    }

    private IEnumerator FindPlayerRoutine()
    {
        while (true)
        {
            CharacterHealth foundPlayer =
                FindFirstObjectByType<CharacterHealth>();

            if (foundPlayer != characterHealth)
            {
                UnbindPlayer();

                if (foundPlayer != null)
                {
                    BindPlayer(foundPlayer);
                }
            }

            // Kiểm tra dự phòng nếu HP được thay đổi trực tiếp
            if (characterHealth != null)
            {
                RefreshHealthBar();
            }

            yield return new WaitForSecondsRealtime(
                Mathf.Max(0.1f, searchInterval)
            );
        }
    }

    private void BindPlayer(CharacterHealth player)
    {
        if (player == null) return;

        characterHealth = player;

        characterHealth.OnHealthChanged += HandleHealthChanged;

        RefreshHealthBar();

        Debug.Log("HealthBarHUD đã kết nối với Player!", this);
    }

    private void UnbindPlayer()
    {
        if (characterHealth != null)
        {
            characterHealth.OnHealthChanged -= HandleHealthChanged;
        }

        characterHealth = null;
    }

    private void HandleHealthChanged(float currentHP, float maxHP)
    {
        UpdateHealthBar(currentHP, maxHP);
    }

    private void RefreshHealthBar()
    {
        if (characterHealth == null) return;

        UpdateHealthBar(
            characterHealth.CurrentHP,
            characterHealth.MaxHP
        );
    }

    private void UpdateHealthBar(float currentHP, float maxHP)
    {
        if (healthBarFill == null || maxHP <= 0f)
            return;

        healthBarFill.fillAmount = Mathf.Clamp01(
            currentHP / maxHP
        );
    }
}
