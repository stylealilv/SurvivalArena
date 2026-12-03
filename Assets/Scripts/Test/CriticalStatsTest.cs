
using UnityEngine;

public class CriticalStatsTest : MonoBehaviour
{
    private CharacterStats characterStats;

    private bool critChanceAdded;
    private bool critDamageAdded;

    private void Start()
    {
        characterStats = GetComponent<CharacterStats>();

        if (characterStats == null)
        {
            Debug.LogError("Không tìm thấy CharacterStats!");
            enabled = false;
            return;
        }

        Debug.Log(
            $"Crit Chance: {characterStats.CritChance * 100f}% | " +
            $"Crit Damage: {characterStats.CritDamageMultiplier * 100f}%"
        );

        Debug.Log("F1: +10% Crit Chance");
        Debug.Log("F2: +0.5 Crit Damage");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1) && !critChanceAdded)
        {
            AddModifier(StatType.CritChance, 0.1f);

            critChanceAdded = true;

            Debug.Log(
                "Crit Chance hiện tại: " +
                characterStats.CritChance * 100f + "%"
            );
        }

        if (Input.GetKeyDown(KeyCode.F2) && !critDamageAdded)
        {
            AddModifier(StatType.CritDamage, 0.5f);

            critDamageAdded = true;

            Debug.Log(
                "Crit Damage hiện tại: " +
                characterStats.CritDamageMultiplier * 100f + "%"
            );
        }
    }

    private void AddModifier(StatType statType, float value)
    {
        StatModifier modifier = new StatModifier
        {
            statType = statType,
            modifierType = StatModifierType.Flat,
            value = value,
            sourceId = "CriticalTest"
        };

        characterStats.AddModifier(modifier);
    }
}
