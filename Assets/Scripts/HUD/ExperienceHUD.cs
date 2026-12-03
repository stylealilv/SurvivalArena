
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExperienceHUD : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text expText;
    [SerializeField] private Image expBarFill;
    [SerializeField] private TMP_Text goldText;

    [Header("Player Search Settings")]
    [SerializeField] private float searchInterval = 0.5f;

    private CharacterStats characterStats;
    private PlayerResourceStorage resourceStorage;
    private ExperienceLevelSystem levelSystem;

    private Coroutine searchCoroutine;

    private int lastLevel = -1;
    private int lastExperience = -1;
    private int lastRequiredExperience = -1;
    private int lastGold = -1;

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
            // Tìm Player nếu chưa kết nối hoặc Player cũ đã bị thay thế
            CharacterStats foundPlayer =
                FindFirstObjectByType<CharacterStats>();

            if (foundPlayer != characterStats)
            {
                UnbindPlayer();

                if (foundPlayer != null)
                {
                    BindPlayer(foundPlayer);
                }
            }

            // Cập nhật HUD để bắt được thay đổi Level
            if (characterStats != null &&
                resourceStorage != null &&
                levelSystem != null)
            {
                RefreshHUD();
            }

            yield return new WaitForSecondsRealtime(
                Mathf.Max(0.1f, searchInterval)
            );
        }
    }

    private void BindPlayer(CharacterStats player)
    {
        if (player == null) return;

        characterStats = player;

        resourceStorage =
            characterStats.GetComponent<PlayerResourceStorage>();

        levelSystem =
            characterStats.GetComponent<ExperienceLevelSystem>();

        if (resourceStorage == null || levelSystem == null)
        {
            Debug.LogError(
                "Player thiếu PlayerResourceStorage hoặc ExperienceLevelSystem!",
                player
            );

            UnbindPlayer();
            return;
        }

        // Đăng ký sự kiện EXP
        resourceStorage.OnExperienceChanged += HandleExperienceChanged;

        // Đăng ký sự kiện Gold
        resourceStorage.OnGoldChanged += HandleGoldChanged;

        // Reset cache để HUD cập nhật ngay khi kết nối Player
        lastLevel = -1;
        lastExperience = -1;
        lastRequiredExperience = -1;
        lastGold = -1;

        RefreshHUD();

        Debug.Log("ExperienceHUD đã kết nối với Player!", this);
    }

    private void UnbindPlayer()
    {
        if (resourceStorage != null)
        {
            resourceStorage.OnExperienceChanged -=
                HandleExperienceChanged;

            resourceStorage.OnGoldChanged -=
                HandleGoldChanged;
        }

        characterStats = null;
        resourceStorage = null;
        levelSystem = null;

        lastLevel = -1;
        lastExperience = -1;
        lastRequiredExperience = -1;
        lastGold = -1;
    }

    private void HandleExperienceChanged(int currentExperience)
    {
        RefreshHUD();
    }

    private void HandleGoldChanged(int currentGold)
    {
        RefreshGold();
    }

    private void RefreshHUD()
    {
        if (characterStats == null ||
            resourceStorage == null ||
            levelSystem == null)
        {
            return;
        }

        int currentLevel = characterStats.CurrentLevel;
        int currentExperience = resourceStorage.CurrentExperience;

        int requiredExperience =
            levelSystem.GetRequiredExperienceForCurrentLevel();

        if (requiredExperience <= 0)
            return;

        // Cập nhật Level và EXP nếu dữ liệu thay đổi
        if (currentLevel != lastLevel ||
            currentExperience != lastExperience ||
            requiredExperience != lastRequiredExperience)
        {
            lastLevel = currentLevel;
            lastExperience = currentExperience;
            lastRequiredExperience = requiredExperience;

            if (levelText != null)
            {
                levelText.text = $"LV. {currentLevel}";
            }

            if (expText != null)
            {
                expText.text =
                    $"{currentExperience} / {requiredExperience} EXP";
            }

            if (expBarFill != null)
            {
                expBarFill.fillAmount = Mathf.Clamp01(
                    (float)currentExperience / requiredExperience
                );
            }
        }

        // Cập nhật Gold
        RefreshGold();
    }

    private void RefreshGold()
    {
        if (resourceStorage == null || goldText == null)
            return;

        int currentGold = resourceStorage.CurrentGold;

        if (currentGold == lastGold)
            return;

        lastGold = currentGold;

        goldText.text = $" Gold {currentGold}";
    }
}
