
using UnityEngine;

public enum CharacterClassType
{
    Mage,
    Fighter,
    Shooter
}

[CreateAssetMenu(
    fileName = "NewCharacterData",
    menuName = "Character/CharacterData"
)]
public class CharacterData : ScriptableObject
{
    [Header("Basic Information")]
    public string characterName;

    [TextArea]
    public string description;

    public Sprite characterIcon;
    public Sprite characterSprite;

    [Header("Character Class")]
    public CharacterClassType classType;

    [Header("Character Stats")]
    public float maxHP;
    public float moveSpeed;

    [Tooltip("Character's flat damage bonus before weapon calculation.")]
    public float baseDamage;

    [Header("Critical Stats")]
    [Range(0f, 1f)]
    [Tooltip("Base critical chance. 0.1 = 10%")]
    public float baseCritChance = 0f;

    [Min(1f)]
    [Tooltip("Critical damage multiplier. 2 = 200% damage")]
    public float baseCritDamage = 0f;

    [Header("Pickup Range")]
    [Min(0f)]
    public float basePickupRange = 0.2f;

    [Header("Class Growth")]
    public CharacterClassGrowthData classGrowthData;

    [Header("Starting Weapon")]
    public WeaponData startingWeapon;
}
