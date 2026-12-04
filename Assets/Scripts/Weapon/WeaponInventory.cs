
using System;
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

    // Thông báo khi vũ khí hoặc Weapon Stats thay đổi.
    public event Action OnWeaponStatsChanged;

    public WeaponData EquippedWeapon => equippedWeapon;

    public WeaponInstance EquippedWeaponInstance =>
        equippedWeaponInstance;

    public List<WeaponData> OwnedWeapons => ownedWeapons;

    public void Initialize(CharacterData characterData)
    {
        if (characterData == null)
        {
            return;
        }

        if (weaponHolder == null)
        {
            return;
        }

        characterStats = GetComponent<CharacterStats>();

        if (characterStats == null)
        {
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
            return;
        }

        if (!AddWeapon(startingWeapon))
        {
            
            return;
        }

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
            
        }

        if (!IsWeaponCompatible(weapon))
        {
            

            return false;
        }

        if (ownedWeapons.Contains(weapon))
        {
            return false;
        }

        if (weapon.weaponPrefab == null)
        {
            

            return false;
        }

        ownedWeapons.Add(weapon);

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
            return false;
        }

        if (weapon.weaponPrefab == null)
        {
            return false;
        }

        if (characterStats == null)
        {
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

        OnWeaponStatsChanged?.Invoke();


        return true;
    }

    // Đồng bộ Weapon Level với Character Level
    public void SetWeaponLevel(int newLevel)
    {
        if (equippedWeaponInstance == null)
            return;

        equippedWeaponInstance.SetLevel(newLevel);

        OnWeaponStatsChanged?.Invoke();
    }
}
