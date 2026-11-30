
using UnityEngine;

public enum CharacterClassType
{
    Mage,
    Fighter,
    Shooter
}

[CreateAssetMenu(fileName = "NewCharacterData", menuName = "Character/CharacterData")]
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

    [Header("Starting Weapon")]
    public WeaponData startingWeapon;
}
    