
using System;
using UnityEngine;

[Serializable]
public class ItemStatBonus
{
    [Header("Stat Information")]
    public StatType statType;

    public StatModifierType modifierType;

    [Tooltip("Flat: 10 = +10. Percent: 0.1 = +10%")]
    public float value;

    public StatModifier ToStatModifier(string sourceId)
    {
        return new StatModifier
        {
            statType = statType,
            modifierType = modifierType,
            value = value,
            sourceId = sourceId
        };
    }
}
