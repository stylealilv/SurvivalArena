
using System;
using UnityEngine;

[Serializable]
public class WeaponInstance
{
    [Header("Weapon Information")]
    public WeaponData weaponData;

    [Header("Runtime Information")]
    public int level = 1;

    private WeaponRuntimeStats runtimeStats;

    public WeaponRuntimeStats RuntimeStats => runtimeStats;

    public float Damage =>
        runtimeStats != null
            ? runtimeStats.FinalDamage
            : 0f;

    public float AttackCooldown =>
        runtimeStats != null
            ? runtimeStats.FinalAttackCooldown
            : 0.1f;

    public float AttackRange =>
        runtimeStats != null
            ? runtimeStats.FinalAttackRange
            : 0f;

    public float CritChance =>
        runtimeStats != null
            ? runtimeStats.FinalCritChance
            : 0f;

    public float CritDamage =>
        runtimeStats != null
            ? runtimeStats.FinalCritDamage
            : 2f;

    public WeaponInstance(
        WeaponData data,
        CharacterStats characterStats,
        int initialLevel
    )
    {
        weaponData = data;

        level = Mathf.Max(1, initialLevel);

        runtimeStats = new WeaponRuntimeStats(
            weaponData,
            characterStats,
            level
        );
    }

    public void SetLevel(int newLevel)
    {
        level = Mathf.Max(1, newLevel);

        if (runtimeStats != null)
        {
            runtimeStats.SetLevel(level);
        }
    }
}
