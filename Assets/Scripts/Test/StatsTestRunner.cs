
using System;
using UnityEngine;

public class StatsTestRunner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CharacterStats characterStats;
    [SerializeField] private WeaponData weaponData;

    private const float Tolerance = 0.01f;

    [ContextMenu("Run Stats Formula Tests")]
    public void RunStatsFormulaTests()
    {
        if (characterStats == null || weaponData == null)
        {
            Debug.LogError(
                "StatsTestRunner: Chưa gán CharacterStats hoặc WeaponData!",
                this
            );
            return;
        }

        string testSource = "StatsTest_" + Guid.NewGuid();

        // Lưu trạng thái ban đầu để đối chiếu
        float originalDamageFlat = characterStats.DamageFlat;
        float originalDamageMultiplier =
            characterStats.DamagePercentMultiplier;

        float originalRangeFlat = characterStats.RangeFlatBonus;
        float originalRangeMultiplier =
            characterStats.RangePercentMultiplier;

        WeaponRuntimeStats runtimeStats =
            new WeaponRuntimeStats(weaponData, characterStats, 1);

        int passed = 0;
        int failed = 0;

        Debug.Log("========== START STATS TEST ==========");

        try
        {
            // TEST 1: Weapon Damage Growth
            runtimeStats.SetLevel(1);

            for (int level = 1; level <= 5; level++)
            {
                runtimeStats.SetLevel(level);

                float expectedDamage =
                    CalculateExpectedWeaponDamage(level);

                Check(
                    $"Weapon Damage Level {level}",
                    runtimeStats.WeaponDamage,
                    expectedDamage,
                    ref passed,
                    ref failed
                );
            }

            // TEST 2: Damage Flat
            string flatSource = testSource + "_DamageFlat";

            characterStats.AddModifier(new StatModifier
            {
                statType = StatType.Damage,
                modifierType = StatModifierType.Flat,
                value = 7f,
                sourceId = flatSource
            });

            float expectedFlatDamage =
                (runtimeStats.WeaponDamage
                + originalDamageFlat
                + 7f)
                * originalDamageMultiplier;

            Check(
                "Damage Flat +7",
                runtimeStats.FinalDamage,
                expectedFlatDamage,
                ref passed,
                ref failed
            );

            characterStats.RemoveModifiersBySource(flatSource);

            // TEST 3: Multiple Damage Percentage
            string percentSource = testSource + "_DamagePercent";

            characterStats.AddModifier(new StatModifier
            {
                statType = StatType.Damage,
                modifierType = StatModifierType.Percent,
                value = 0.2f,
                sourceId = percentSource
            });

            characterStats.AddModifier(new StatModifier
            {
                statType = StatType.Damage,
                modifierType = StatModifierType.Percent,
                value = 0.3f,
                sourceId = percentSource
            });

            float expectedDamagePercent =
                (runtimeStats.WeaponDamage + originalDamageFlat)
                * originalDamageMultiplier
                * 1.2f
                * 1.3f;

            Check(
                "Damage Percentage +20% and +30%",
                runtimeStats.FinalDamage,
                expectedDamagePercent,
                ref passed,
                ref failed
            );

            characterStats.RemoveModifiersBySource(percentSource);

            // TEST 4: Range Flat then Percentage
            string rangeSource = testSource + "_Range";

            characterStats.AddModifier(new StatModifier
            {
                statType = StatType.Range,
                modifierType = StatModifierType.Flat,
                value = 2f,
                sourceId = rangeSource
            });

            characterStats.AddModifier(new StatModifier
            {
                statType = StatType.Range,
                modifierType = StatModifierType.Percent,
                value = 0.2f,
                sourceId = rangeSource
            });

            float weaponRange =
                weaponData.attackRange
                + weaponData.rangePerLevel
                * (runtimeStats.WeaponLevel - 1);

            float expectedRange =
                (weaponRange + originalRangeFlat + 2f)
                * originalRangeMultiplier
                * 1.2f;

            Check(
                "Range Flat +2 then Percentage +20%",
                runtimeStats.FinalAttackRange,
                expectedRange,
                ref passed,
                ref failed
            );

            characterStats.RemoveModifiersBySource(rangeSource);

            // TEST 5: Remove Modifier
            string removeSource = testSource + "_Remove";

            characterStats.AddModifier(new StatModifier
            {
                statType = StatType.Damage,
                modifierType = StatModifierType.Flat,
                value = 5f,
                sourceId = removeSource
            });

            characterStats.RemoveModifiersBySource(removeSource);

            Check(
                "Remove Damage Modifier",
                characterStats.DamageFlat,
                originalDamageFlat,
                ref passed,
                ref failed
            );

            Check(
                "Restore Damage Multiplier",
                characterStats.DamagePercentMultiplier,
                originalDamageMultiplier,
                ref passed,
                ref failed
            );

            Check(
                "Restore Range Flat",
                characterStats.RangeFlatBonus,
                originalRangeFlat,
                ref passed,
                ref failed
            );

            Check(
                "Restore Range Multiplier",
                characterStats.RangePercentMultiplier,
                originalRangeMultiplier,
                ref passed,
                ref failed
            );
        }
        finally
        {
            // Đảm bảo dọn các Modifier thử nghiệm
            characterStats.RemoveModifiersBySource(testSource + "_DamageFlat");
            characterStats.RemoveModifiersBySource(testSource + "_DamagePercent");
            characterStats.RemoveModifiersBySource(testSource + "_Range");
            characterStats.RemoveModifiersBySource(testSource + "_Remove");
        }

        Debug.Log("========== STATS TEST RESULT ==========");
        Debug.Log($"PASS: {passed}");
        Debug.Log($"FAIL: {failed}");

        if (failed == 0)
        {
            Debug.Log("ALL STATS TESTS PASSED!");
        }
        else
        {
            Debug.LogError("SOME STATS TESTS FAILED!");
        }
    }

    private float CalculateExpectedWeaponDamage(int level)
    {
        float damage = weaponData.damage;

        for (int i = 0; i < level - 1; i++)
        {
            float growthMultiplier =
                1f + i * weaponData.damageGrowthReduction;

            damage +=
                weaponData.baseDamageGrowth / growthMultiplier;
        }

        return Mathf.Max(0f, damage);
    }

    private void Check(
        string testName,
        float actual,
        float expected,
        ref int passed,
        ref int failed
    )
    {
        bool isPassed = Mathf.Abs(actual - expected) <= Tolerance;

        if (isPassed)
        {
            passed++;

            Debug.Log(
                $"<color=green>[PASS]</color> {testName} | " +
                $"Actual: {actual:F2} | Expected: {expected:F2}"
            );
        }
        else
        {
            failed++;

            Debug.LogError(
                $"[FAIL] {testName} | " +
                $"Actual: {actual:F2} | Expected: {expected:F2}"
            );
        }
    }
}
