using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BrotatoStatsPanelUI : MonoBehaviour
{
    public enum StatId
    {
        MaxHP,
        HPRegeneration,
        Armor,
        Dodge,
        Damage,
        AttackSpeed,
        CritChance,
        CritDamage,
        Range,
        MoveSpeed,
        PickupRange,
        Luck,
        ItemPrice,
        XPGain
    }

    [Serializable]
    public class StatRow
    {
        public StatId statId;
        public string displayName;
        public Image icon;
        public TMP_Text nameText;
        public TMP_Text valueText;
    }

    [Header("References")]
    [SerializeField] private CharacterStats characterStats;
    [SerializeField] private WeaponInventory weaponInventory;

    [Header("Stat Rows")]
    [SerializeField]
    private List<StatRow> statRows =
        new List<StatRow>();

    [Header("Display Settings")]
    [SerializeField] private int decimalPlaces = 1;

    private Coroutine bindCoroutine;
    private bool isSubscribed;

    private void Awake()
    {
        InitializeRows();
    }

    private void OnEnable()
    {
        bindCoroutine = StartCoroutine(BindWhenReady());
    }

    private void OnDisable()
    {
        UnsubscribeEvents();

        if (bindCoroutine != null)
        {
            StopCoroutine(bindCoroutine);
            bindCoroutine = null;
        }
    }

    private IEnumerator BindWhenReady()
    {
        // Chờ CharacterSpawner tạo Player.
        while (characterStats == null)
        {
            characterStats =
                FindAnyObjectByType<CharacterStats>();

            if (characterStats == null)
                yield return null;
        }

        if (weaponInventory == null)
        {
            weaponInventory =
                characterStats.GetComponent<WeaponInventory>();
        }

        SubscribeEvents();

        RefreshStats();

        bindCoroutine = null;
    }

    private void SubscribeEvents()
    {
        if (isSubscribed)
            return;

        if (characterStats != null)
            characterStats.OnStatsChanged += RefreshStats;

        if (weaponInventory != null)
            weaponInventory.OnWeaponStatsChanged += RefreshStats;

        isSubscribed = true;
    }

    private void UnsubscribeEvents()
    {
        if (!isSubscribed)
            return;

        if (characterStats != null)
            characterStats.OnStatsChanged -= RefreshStats;

        if (weaponInventory != null)
            weaponInventory.OnWeaponStatsChanged -= RefreshStats;

        isSubscribed = false;
    }

    private void InitializeRows()
    {
        foreach (StatRow row in statRows)
        {
            if (row == null)
                continue;

            if (row.nameText != null)
                row.nameText.text = row.displayName;

            if (row.valueText != null)
                row.valueText.text = "--";
        }
    }

    public void RefreshStats()
    {
        if (characterStats == null ||
            characterStats.Data == null)
            return;

        if (weaponInventory == null)
        {
            weaponInventory =
                characterStats.GetComponent<WeaponInventory>();
        }

        foreach (StatRow row in statRows)
        {
            if (row == null || row.valueText == null)
                continue;

            row.valueText.text = GetStatValue(row.statId);
        }
    }

    private string GetStatValue(StatId statId)
    {
        switch (statId)
        {
            case StatId.MaxHP:
                return FormatNumber(characterStats.MaxHP);

            case StatId.HPRegeneration:
                return FormatSigned(characterStats.HPRegeneration)
                    + "/s";

            case StatId.Armor:
                return FormatSigned(characterStats.Armor);

            case StatId.Dodge:
                return FormatPercent(characterStats.DodgeChance);

            case StatId.Damage:
                return FormatNumber(CalculateDisplayFinalDamage());

            case StatId.AttackSpeed:
                return FormatSignedPercent(
                    characterStats.AttackSpeedMultiplier - 1f
                );

            case StatId.CritChance:
                return FormatPercent(characterStats.CritChance);

            case StatId.CritDamage:
                return FormatPercent(
                    characterStats.CritDamageMultiplier
                );

            case StatId.Range:
                return FormatSignedPercent(
                    characterStats.RangePercentMultiplier - 1f
                );

            case StatId.MoveSpeed:
                return FormatSignedPercent(
                    CalculateMoveSpeedBonus()
                );

            case StatId.PickupRange:
                return FormatNumber(characterStats.PickupRange);

            case StatId.Luck:
                return FormatSigned(characterStats.Luck);

            case StatId.ItemPrice:
                return "-" + FormatPercent(characterStats.ItemPrice);

            case StatId.XPGain:
                return FormatSignedPercent(characterStats.XPGain);

            default:
                return "--";
        }
    }

    private float CalculateDisplayFinalDamage()
    {
        if (weaponInventory != null &&
            weaponInventory.EquippedWeaponInstance != null)
        {
            return weaponInventory.EquippedWeaponInstance.Damage;
        }

        return Mathf.Max(
            0f,
            characterStats.DamageFlat * characterStats.DamagePercentMultiplier
        );
    }

    private float CalculateMoveSpeedBonus()
    {
        CharacterData data = characterStats.Data;

        if (data == null || data.moveSpeed <= 0.0001f)
            return 0f;

        return characterStats.MoveSpeed / data.moveSpeed - 1f;
    }

    private string FormatNumber(float value)
    {
        return value.ToString("F" + decimalPlaces);
    }

    private string FormatSigned(float value)
    {
        string sign = value > 0f ? "+" : "";

        return sign + FormatNumber(value);
    }

    private string FormatPercent(float value)
    {
        return (value * 100f).ToString("F" + decimalPlaces) + "%";
    }

    private string FormatSignedPercent(float value)
    {
        float percent = value * 100f;
        string sign = percent > 0f ? "+" : "";

        return sign
            + percent.ToString("F" + decimalPlaces)
            + "%";
    }
}