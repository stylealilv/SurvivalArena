
using System;
using UnityEngine;

public enum StatModifierType
{
    Flat,
    Percent
}

[Serializable]
public class StatModifier
{
    [Header("Modifier Information")]
    public StatType statType;

    public StatModifierType modifierType;

    [Tooltip("Flat: 10 = +10. Percent: 0.1 = +10%")]
    public float value;

    [Tooltip("Identifier used to remove modifiers from a specific source")]
    public string sourceId;
}
