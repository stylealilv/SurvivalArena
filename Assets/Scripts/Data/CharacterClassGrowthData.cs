
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewClassGrowthData",
    menuName = "Character/Class Growth Data"
)]
public class CharacterClassGrowthData : ScriptableObject
{
    [Header("Character Class")]
    public CharacterClassType classType;

    [Header("Growth Per Level")]
    [Min(0f)]
    public float maxHPPerLevel;

    [Min(0f)]
    public float moveSpeedPerLevel;

    [Min(0f)]
    public float damagePerLevel;

    [Tooltip("Attack speed growth per level. Example: 0.02 = 2%")]
    [Min(0f)]
    public float attackSpeedPercentPerLevel;
}
