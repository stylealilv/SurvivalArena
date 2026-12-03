
using System.Collections.Generic;
using UnityEngine;

public class WeaponInventory : MonoBehaviour
{
    [Header("Weapon Inventory")]
    [SerializeField]
    private List<WeaponData> ownedWeapons = new List<WeaponData>();

    [Header("Weapon Holder")]
    [SerializeField] private Transform weaponHolder;

    private CharacterClassType characterClass;
    private CharacterStats characterStats;

    private WeaponData equippedWeapon;
    private WeaponInstance equippedWeaponInstance;
    private GameObject equippedWeaponObject;

    public WeaponData EquippedWeapon => equippedWeapon;

    public WeaponInstance EquippedWeaponInstance =>
        equippedWeaponInstance;

    public List<WeaponData> OwnedWeapons => ownedWeapons;

    public void Initialize(CharacterData characterData)
    {
        if (characterData == null)
        {
            Debug.LogError("CharacterData is null!", this);
            return;
        }

        if (weaponHolder == null)
        {
            Debug.LogError("WeaponHolder chưa được gán!", this);
            return;
        }

        characterStats = GetComponent<CharacterStats>();

        if (characterStats == null)
        {
            Debug.LogError("CharacterStats chưa tồn tại!", this);
            return;
        }

        characterClass = characterData.classType;

        ownedWeapons.Clear();

        equippedWeapon = null;
        equippedWeaponInstance = null;

        if (equippedWeaponObject != null)
        {
            Destroy(equippedWeaponObject);
            equippedWeaponObject = null;
        }

        WeaponData startingWeapon = characterData.startingWeapon;

        if (startingWeapon == null)
        {
            Debug.LogError("Character has no starting weapon!", this);
            return;
        }

        if (!AddWeapon(startingWeapon))
        {
            Debug.LogError(
                "Không thể thêm Starting Weapon vào Inventory!",
                this
            );
            return;
        }

        Debug.Log("Weapon Inventory initialized!");
    }

    private bool IsWeaponCompatible(WeaponData weapon)
    {
        if (weapon == null)
            return false;

        switch (characterClass)
        {
            case CharacterClassType.Mage:
                return weapon.weaponType == WeaponType.Magic;

            case CharacterClassType.Fighter:
                return weapon.weaponType == WeaponType.Melee;

            case CharacterClassType.Shooter:
                return weapon.weaponType == WeaponType.Ranged;

            default:
                return false;
        }
    }

    public bool AddWeapon(WeaponData weapon)
    {
        if (weapon == null)
        {
            Debug.LogWarning("Weapon is null!", this);
            return false;
        }

        if (!IsWeaponCompatible(weapon))
        {
            Debug.LogWarning(
                characterClass + " cannot use " +
                weapon.weaponType + " weapon!",
                this
            );

            return false;
        }

        if (ownedWeapons.Contains(weapon))
        {
            Debug.LogWarning("Weapon already exists in inventory!", this);
            return false;
        }

        if (weapon.weaponPrefab == null)
        {
            Debug.LogError(
                weapon.weaponName + " chưa có Weapon Prefab!",
                this
            );

            return false;
        }

        ownedWeapons.Add(weapon);

        // Nếu chưa có vũ khí được trang bị,
        // phải trang bị thành công mới xem AddWeapon là thành công.
        if (equippedWeapon == null)
        {
            if (!EquipWeapon(weapon))
            {
                ownedWeapons.Remove(weapon);
                return false;
            }
        }

        return true;
    }

    public bool EquipWeapon(WeaponData weapon)
    {
        if (weapon == null || !ownedWeapons.Contains(weapon))
        {
            Debug.LogWarning("Cannot equip this weapon!", this);
            return false;
        }

        if (weapon.weaponPrefab == null)
        {
            Debug.LogError("Weapon Prefab chưa được gán!", this);
            return false;
        }

        if (characterStats == null)
        {
            Debug.LogError("CharacterStats chưa được khởi tạo!", this);
            return false;
        }

        WeaponInstance newInstance = new WeaponInstance(
            weapon,
            characterStats,
            characterStats.CurrentLevel
        );

        GameObject newWeaponObject = Instantiate(
            weapon.weaponPrefab,
            weaponHolder
        );

        newWeaponObject.transform.localPosition = Vector3.zero;
        newWeaponObject.transform.localRotation = Quaternion.identity;

        WeaponBase weaponBase =
            newWeaponObject.GetComponent<WeaponBase>();

        if (weaponBase == null)
        {
            Debug.LogError(
                "Weapon Prefab thiếu WeaponBase!",
                newWeaponObject
            );

            Destroy(newWeaponObject);
            return false;
        }

        weaponBase.Initialize(newInstance);

        if (equippedWeaponObject != null)
        {
            Destroy(equippedWeaponObject);
        }

        equippedWeapon = weapon;
        equippedWeaponInstance = newInstance;
        equippedWeaponObject = newWeaponObject;

        Debug.Log("Equipped weapon: " + weapon.weaponName);

        return true;
    }

    // Đồng bộ Weapon Level với Character Level
    public void SetWeaponLevel(int newLevel)
    {
        if (equippedWeaponInstance == null)
            return;

        equippedWeaponInstance.SetLevel(newLevel);
    }
}
