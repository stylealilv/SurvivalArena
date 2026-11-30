
using System;
using UnityEngine;

[Serializable]
public class WeaponInstance
{
    [Header("Weapon Information")]
    public WeaponData weaponData;

    [Header("Upgrade")]
    public int level = 1;

    public float Damage
    {
        get
        {
            if (weaponData == null) return 0f;

            return weaponData.damage +
                   (level - 1) * weaponData.damagePerLevel;
        }
    }

    public float AttackCooldown
    {
        get
        {
            if (weaponData == null) return 0.1f;

            return Mathf.Max(
                0.1f,
                weaponData.attackCooldown -
                (level - 1) * weaponData.cooldownReductionPerLevel
            );
        }
    }

    public float AttackRange
    {
        get
        {
            if (weaponData == null) return 0f;

            return weaponData.attackRange +
                   (level - 1) * weaponData.rangePerLevel;
        }
    }

    public WeaponInstance(WeaponData data)
    {
        weaponData = data;
        level = 1;
    }

    public void Upgrade()
    {
        level++;
    }
}
