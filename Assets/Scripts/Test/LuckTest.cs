
using UnityEngine;

public class LuckTest : MonoBehaviour
{
    private void Start()
    {
        CharacterStats characterStats =
            GetComponent<CharacterStats>();

        if (characterStats == null)
        {
            Debug.LogError("Không tìm thấy CharacterStats!", this);
            return;
        }

        StatModifier luckModifier = new StatModifier
        {
            statType = StatType.Luck,
            modifierType = StatModifierType.Flat,
            value = 5f,
            sourceId = "TestLuck"
        };

        characterStats.AddModifier(luckModifier);

        Debug.Log(
            $"Luck hiện tại của Player: {characterStats.Luck}",
            this
        );
    }
}
