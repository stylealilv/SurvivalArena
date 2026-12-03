
using UnityEngine;

public class PickupRangeTest : MonoBehaviour
{
    private CharacterStats characterStats;

    private void Start()
    {
        characterStats = GetComponent<CharacterStats>();

        if (characterStats == null)
        {
            Debug.LogError("Không tìm thấy CharacterStats!");
            return;
        }

        Debug.Log("Pickup Range ban đầu: " + characterStats.PickupRange);

        StatModifier modifier = new StatModifier
        {
            statType = StatType.PickupRange,
            modifierType = StatModifierType.Flat,
            value = 0.25f,
            sourceId = "PickupTest"
        };

        characterStats.AddModifier(modifier);

        Debug.Log("Pickup Range sau khi tăng: " + characterStats.PickupRange);
    }
}
