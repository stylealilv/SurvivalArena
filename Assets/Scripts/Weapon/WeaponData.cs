
using UnityEngine;

[CreateAssetMenu(fileName = "NewWeapon", menuName = "Game/Weapon Data"
)]
public class WeaponData : ScriptableObject
{
    [Header("Weapon Information")]
    public string weaponID;
    public string weaponName;

    [TextArea]
    public string description;

    [Header("Weapon Visual")]
    public Sprite weaponIcon;
    public GameObject weaponPrefab;

    [Header("Combat Stats")]
    public float baseDamage;
    public float attackCooldown;
    public float attackRange;
}
