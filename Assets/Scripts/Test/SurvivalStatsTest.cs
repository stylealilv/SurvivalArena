
using UnityEngine;

public class SurvivalStatsTest : MonoBehaviour
{
    private CharacterStats characterStats;
    private CharacterHealth characterHealth;

    private bool maxHPTested;
    private bool regenTested;
    private bool armorTested;
    private bool dodgeTested;

    private void Start()
    {
        characterStats = GetComponent<CharacterStats>();
        characterHealth = GetComponent<CharacterHealth>();

        if (characterStats == null || characterHealth == null)
        {
            Debug.LogError("Không tìm thấy CharacterStats hoặc CharacterHealth!");
            enabled = false;
            return;
        }

        Debug.Log("Survival Stats Test Ready!");
        Debug.Log("F1: +20 MaxHP");
        Debug.Log("F2: +2 HP Regeneration");
        Debug.Log("F3: +10 Armor");
        Debug.Log("F4: +50% Dodge");
        Debug.Log("F5: Test nhận 10 Damage");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1) && !maxHPTested)
        {
            AddTestModifier(StatType.MaxHP, 20f);
            maxHPTested = true;

            Debug.Log("Đã thêm 20 MaxHP. MaxHP hiện tại: " + characterStats.MaxHP);
        }

        if (Input.GetKeyDown(KeyCode.F2) && !regenTested)
        {
            AddTestModifier(StatType.HPRegeneration, 2f);
            regenTested = true;

            Debug.Log("Đã thêm 2 HP Regeneration.");
        }

        if (Input.GetKeyDown(KeyCode.F3) && !armorTested)
        {
            AddTestModifier(StatType.Armor, 10f);
            armorTested = true;

            Debug.Log("Đã thêm 10 Armor. Armor hiện tại: " + characterStats.Armor);
        }

        if (Input.GetKeyDown(KeyCode.F4) && !dodgeTested)
        {
            AddTestModifier(StatType.Dodge, 0.5f);
            dodgeTested = true;

            Debug.Log("Đã thêm 50% Dodge. Dodge hiện tại: " + characterStats.DodgeChance * 100f + "%");
        }

        if (Input.GetKeyDown(KeyCode.F5))
        {
            Debug.Log("HP trước khi nhận damage: " + characterHealth.CurrentHP);

            characterHealth.TakeDamage(10f);

            Debug.Log("HP sau khi nhận damage: " + characterHealth.CurrentHP);
        }
    }

    private void AddTestModifier(StatType statType, float value)
    {
        StatModifier modifier = new StatModifier
        {
            statType = statType,
            modifierType = StatModifierType.Flat,
            value = value,
            sourceId = "SurvivalTest"
        };

        characterStats.AddModifier(modifier);
    }
}
