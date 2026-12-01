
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

    private WeaponData equippedWeapon;
    private WeaponInstance equippedWeaponInstance;
    private GameObject equippedWeaponObject;

    public WeaponData EquippedWeapon => equippedWeapon;
    public WeaponInstance EquippedWeaponInstance => equippedWeaponInstance;
    public List<WeaponData> OwnedWeapons => ownedWeapons;

    public void Initialize(CharacterData characterData)
    {
        if (characterData == null)
        {
            Debug.LogError("CharacterData is null!");
            return;
        }

        if (weaponHolder == null)
        {
            Debug.LogError("WeaponHolder chưa được gán!", this);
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
            Debug.LogError("Character has no starting weapon!");
            return;
        }

        AddWeapon(startingWeapon);

        Debug.Log("Weapon Inventory initialized!");
    }

    private bool IsWeaponCompatible(WeaponData weapon)
    {
        if (weapon == null) return false;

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
            Debug.LogWarning("Weapon is null!");
            return false;
        }

        if (!IsWeaponCompatible(weapon))
        {
            Debug.LogWarning(
                characterClass + " cannot use " +
                weapon.weaponType + " weapon!"
            );
            return false;
        }

        if (ownedWeapons.Contains(weapon))
        {
            Debug.LogWarning("Weapon already exists in inventory!");
            return false;
        }

        if (weapon.weaponPrefab == null)
        {
            Debug.LogError(
                weapon.weaponName + " chưa có Weapon Prefab!"
            );
            return false;
        }

        ownedWeapons.Add(weapon);

        if (equippedWeapon == null)
        {
            EquipWeapon(weapon);
        }

        return true;
    }

    public bool EquipWeapon(WeaponData weapon)
    {
        if (weapon == null || !ownedWeapons.Contains(weapon))
        {
            Debug.LogWarning("Cannot equip this weapon!");
            return false;
        }

        if (weapon.weaponPrefab == null)
        {
            Debug.LogError("Weapon Prefab chưa được gán!");
            return false;
        }

        // Tạo WeaponInstance
        WeaponInstance newInstance = new WeaponInstance(weapon);

        // Tạo Weapon Prefab
        GameObject newWeaponObject = Instantiate(
            weapon.weaponPrefab,
            weaponHolder
        );

        newWeaponObject.transform.localPosition = Vector3.zero;
        newWeaponObject.transform.localRotation = Quaternion.identity;

        // Kiểm tra WeaponBase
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

        // Khởi tạo chỉ số cho vũ khí
        weaponBase.Initialize(newInstance);

        // Hủy vũ khí cũ sau khi vũ khí mới đã hợp lệ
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
}
