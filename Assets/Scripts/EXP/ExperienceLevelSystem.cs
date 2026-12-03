
using UnityEngine;

[RequireComponent(typeof(PlayerResourceStorage))]
[RequireComponent(typeof(CharacterStats))]
public class ExperienceLevelSystem : MonoBehaviour
{
    [Header("Experience Settings")]
    [Min(1)]
    [SerializeField] private int baseExperienceRequired = 20;

    [Min(0.1f)]
    [SerializeField] private float growthRate = 1.5f;

    private PlayerResourceStorage resourceStorage;
    private CharacterStats characterStats;

    private bool isProcessing;

    private void Awake()
    {
        resourceStorage = GetComponent<PlayerResourceStorage>();
        characterStats = GetComponent<CharacterStats>();
    }

    private void OnEnable()
    {
        if (resourceStorage != null)
        {
            resourceStorage.OnExperienceChanged +=
                HandleExperienceChanged;
        }
    }

    private void Start()
    {
        ProcessLevelUps();
    }

    private void OnDisable()
    {
        if (resourceStorage != null)
        {
            resourceStorage.OnExperienceChanged -=
                HandleExperienceChanged;
        }
    }

    private void HandleExperienceChanged(int currentExperience)
    {
        Debug.Log(
            $"[EXP EVENT] EXP hiện tại: {currentExperience}",
            this
        );

        ProcessLevelUps();
    }

    private void ProcessLevelUps()
    {
        if (isProcessing) return;

        if (resourceStorage == null || characterStats == null)
            return;

        if (characterStats.Data == null ||
            characterStats.Data.classGrowthData == null)
        {
            Debug.LogError(
                "CharacterStats chưa được Initialize đúng cách!",
                this
            );

            return;
        }

        isProcessing = true;

        try
        {
            while (true)
            {
                int currentLevel = characterStats.CurrentLevel;

                int requiredExperience =
                    CalculateRequiredExperience(currentLevel);

                Debug.Log(
                    $"[LEVEL CHECK] Level: {currentLevel} | " +
                    $"EXP hiện tại: {resourceStorage.CurrentExperience} | " +
                    $"EXP cần: {requiredExperience}",
                    this
                );

                if (resourceStorage.CurrentExperience < requiredExperience)
                    break;

                bool spent =
                    resourceStorage.SpendExperience(requiredExperience);

                if (!spent)
                    break;

                characterStats.ApplyLevelGrowth();

                Debug.Log(
                    $"LEVEL UP! Character Level: {characterStats.CurrentLevel} | " +
                    $"EXP còn lại: {resourceStorage.CurrentExperience}",
                    this
                );
            }
        }
        finally
        {
            isProcessing = false;
        }
    }

    // Hàm để HUD lấy lượng EXP cần cho Level hiện tại
    public int GetRequiredExperienceForCurrentLevel()
    {
        if (characterStats == null)
            return 0;

        return CalculateRequiredExperience(
            characterStats.CurrentLevel
        );
    }

    private int CalculateRequiredExperience(int currentLevel)
    {
        float requiredExperience =
            baseExperienceRequired * Mathf.Pow(currentLevel, growthRate);

        return Mathf.Max(
            1,
            Mathf.CeilToInt(requiredExperience)
        );
    }
}
