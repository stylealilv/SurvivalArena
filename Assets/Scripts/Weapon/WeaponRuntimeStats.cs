
using UnityEngine;

public class WeaponRuntimeStats
{
    private readonly WeaponData weaponData;
    private readonly CharacterStats characterStats;

    private int weaponLevel = 1;

    public int WeaponLevel => weaponLevel;

    // Damage gốc của Weapon sau khi tính tăng trưởng
    public float WeaponDamage
    {
        get
        {
            if (weaponData == null)
                return 0f;

            return CalculateWeaponDamage();
        }
    }

    // Final Damage sau khi kết hợp Character và Weapon
    public float FinalDamage
    {
        get
        {
            if (weaponData == null)
                return 0f;

            float characterFlatDamage =
                characterStats != null
                    ? characterStats.DamageFlat
                    : 0f;

            float characterDamageMultiplier =
                characterStats != null
                    ? characterStats.DamagePercentMultiplier
                    : 1f;

            return Mathf.Max(
                0f,
                (WeaponDamage + characterFlatDamage)
                * characterDamageMultiplier
            );
        }
    }

    // Final Attack Cooldown
    public float FinalAttackCooldown
    {
        get
        {
            if (weaponData == null)
                return 0.1f;

            float cooldown =
                weaponData.attackCooldown
                - (weaponLevel - 1)
                * weaponData.cooldownReductionPerLevel;

            float attackSpeedMultiplier =
                characterStats != null
                    ? characterStats.AttackSpeedMultiplier
                    : 1f;

            return Mathf.Max(
                0.1f,
                cooldown / Mathf.Max(0.01f, attackSpeedMultiplier)
            );
        }
    }

    // Final Attack Range
    public float FinalAttackRange
    {
        get
        {
            if (weaponData == null)
                return 0f;

            float characterFlatRange =
                characterStats != null
                    ? characterStats.RangeFlatBonus
                    : 0f;

            float characterRangeMultiplier =
                characterStats != null
                    ? characterStats.RangePercentMultiplier
                    : 1f;

            float weaponRange =
                weaponData.attackRange
                + (weaponLevel - 1)
                * weaponData.rangePerLevel;

            return Mathf.Max(
                0f,
                (weaponRange + characterFlatRange)
                * characterRangeMultiplier
            );
        }
    }

    // Final Critical Chance
    public float FinalCritChance
    {
        get
        {
            return characterStats != null
                ? characterStats.CritChance
                : 0f;
        }
    }

    // Final Critical Damage Multiplier
    public float FinalCritDamage
    {
        get
        {
            return characterStats != null
                ? characterStats.CritDamageMultiplier
                : 2f;
        }
    }

    public WeaponRuntimeStats(
        WeaponData data,
        CharacterStats stats,
        int initialLevel
    )
    {
        weaponData = data;
        characterStats = stats;

        SetLevel(initialLevel);
    }

    public void SetLevel(int newLevel)
    {
        weaponLevel = Mathf.Max(1, newLevel);
    }

    // Damage tăng trưởng giảm dần theo Level
    private float CalculateWeaponDamage()
    {
        float damage = weaponData.damage;

        float baseGrowth = weaponData.baseDamageGrowth;
        float reduction = weaponData.damageGrowthReduction;

        for (int i = 0; i < weaponLevel - 1; i++)
        {
            float growthMultiplier = 1f + i * reduction;

            damage += baseGrowth / growthMultiplier;
        }

        return Mathf.Max(0f, damage);
    }
}
