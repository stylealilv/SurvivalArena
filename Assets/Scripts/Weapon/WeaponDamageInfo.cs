
using UnityEngine;

public struct WeaponDamageInfo
{
    public float BaseDamage { get; private set; }
    public float CritChance { get; private set; }
    public float CritDamageMultiplier { get; private set; }

    public WeaponDamageInfo(
        float damage,
        float critChance,
        float critDamageMultiplier
    )
    {
        BaseDamage = Mathf.Max(0f, damage);
        CritChance = Mathf.Clamp01(critChance);
        CritDamageMultiplier = Mathf.Max(1f, critDamageMultiplier);
    }

    public float RollDamage(out bool isCritical)
    {
        isCritical = Random.value < CritChance;

        if (isCritical)
        {
            return BaseDamage * CritDamageMultiplier;
        }

        return BaseDamage;
    }
}
