
using UnityEngine;

[RequireComponent(typeof(CharacterStats))]
public class XPGainTest : MonoBehaviour
{
    private CharacterStats characterStats;

    private int modifierCount = 0;

    private const float XP_GAIN_PER_PRESS = 0.1f;

    private void Awake()
    {
        characterStats = GetComponent<CharacterStats>();
    }

    private void Update()
    {
        // Chờ CharacterStats được Initialize
        if (characterStats.Data == null)
            return;

        if (Input.GetKeyDown(KeyCode.F1))
        {
            IncreaseXPGain();
        }
    }

    private void IncreaseXPGain()
    {
        modifierCount++;

        StatModifier xpModifier = new StatModifier
        {
            statType = StatType.XPGain,
            modifierType = StatModifierType.Percent,
            value = XP_GAIN_PER_PRESS,
            sourceId = $"TestXPGain_{modifierCount}"
        };

        characterStats.AddModifier(xpModifier);

        Debug.Log(
            $"Đã nhấn F1 {modifierCount} lần | " +
            $"XPGain hiện tại: {characterStats.XPGain * 100f}%"
        );
    }
}
