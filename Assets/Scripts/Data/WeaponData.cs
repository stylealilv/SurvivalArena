using UnityEngine;
using UnityEngine.Serialization;

public enum WeaponType
{
    Magic,
    Melee,
    Ranged
}

[CreateAssetMenu(
    fileName = "NewWeaponData",
    menuName = "Weapon/WeaponData"
)]
public class WeaponData : ScriptableObject
{
    [Header("Basic Information")]
    public string weaponName;

    [TextArea]
    public string description;

    public Sprite weaponIcon;

    [Header("Weapon Type")]
    public WeaponType weaponType;

    [Header("Weapon Prefab")]
    public GameObject weaponPrefab;

    [Header("Base Stats")]
    public float damage = 10f;
    public float attackCooldown = 2f;
    public float attackRange = 5f;

    [Header("Damage Growth - Diminishing")]
    [FormerlySerializedAs("damagePerLevel")]
    public float baseDamageGrowth = 5f;

    [Range(0f, 1f)]
    public float damageGrowthReduction = 0.25f;

    [Header("Other Stats Per Level")]
    public float cooldownReductionPerLevel = 0.2f;
    public float rangePerLevel = 0.5f;
}