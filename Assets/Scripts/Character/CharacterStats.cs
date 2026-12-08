using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterMovement))]
[RequireComponent(typeof(CharacterHealth))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CharacterClassHandler))]
[RequireComponent(typeof(WeaponInventory))]
public class CharacterStats : MonoBehaviour
{
    private CharacterData characterData;
    private CharacterClassGrowthData growthData;

    private CharacterMovement movement;
    private CharacterHealth health;
    private SpriteRenderer spriteRenderer;
    private CharacterClassHandler classHandler;
    private WeaponInventory weaponInventory;
    private PickupRangeCollector pickupRangeCollector;

    private int currentLevel = 1;

    private const float MAX_PICKUP_RANGE = 3f;
    private const float MAX_ITEM_PRICE_DISCOUNT = 0.3f;

    // STAT LIMITS (Trần chỉ số cứng)
    private const float MAX_ATTACK_SPEED = 1.2f;
    private const float MAX_CRIT_DAMAGE = 2.5f;
    private const float MAX_CRIT_CHANCE = 0.8f;
    private const float MAX_DODGE_CHANCE = 0.6f;
    private const float MAX_MOVE_SPEED_MULTIPLIER = 1.5f;

    // Base Stats
    private float baseMaxHP;
    private float baseMoveSpeed;
    private float baseDamage;
    private float baseAttackSpeed = 1f;
    private float basePickupRange;
    private float baseCritChance;
    private float baseCritDamage = 2f;

    // Growth Stats
    private float growthMaxHP;
    private float growthMoveSpeed;
    private float growthDamage;
    private float growthAttackSpeed;

    // Modifiers
    private readonly List<StatModifier> modifiers =
        new List<StatModifier>();

    // Events
    public event Action OnStatsChanged;

    // Final Character Stats
    public float MaxHP { get; private set; }
    public float MoveSpeed { get; private set; }

    public float DamageFlat { get; private set; }
    public float DamagePercentMultiplier { get; private set; } = 1f;

    public float AttackSpeedMultiplier { get; private set; } = 1f;

    public float RangeFlatBonus { get; private set; }
    public float RangePercentMultiplier { get; private set; } = 1f;

    // Survival Stats
    public float HPRegeneration { get; private set; }
    public float Armor { get; private set; }
    public float DodgeChance { get; private set; }

    // Movement Stats
    public float PickupRange { get; private set; }

    // Critical Stats
    public float CritChance { get; private set; }
    public float CritDamageMultiplier { get; private set; } = 2f;

    // Economy Stats
    public float Luck { get; private set; }
    public float ItemPrice { get; private set; }
    public float XPGain { get; private set; }

    public int CurrentLevel => currentLevel;
    public CharacterData Data => characterData;

    private void Awake()
    {
        movement = GetComponent<CharacterMovement>();
        health = GetComponent<CharacterHealth>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        classHandler = GetComponent<CharacterClassHandler>();
        weaponInventory = GetComponent<WeaponInventory>();

        pickupRangeCollector =
            GetComponentInChildren<PickupRangeCollector>(true);
    }

    // =========================================
    // INITIALIZATION
    // =========================================

    public void Initialize(CharacterData data)
    {
        if (data == null)
        {
            Debug.LogError("CharacterData is NULL!", this);
            return;
        }

        if (data.classGrowthData == null)
        {
            Debug.LogError(
                "CharacterData chưa được gán CharacterClassGrowthData!",
                this
            );
            return;
        }

        if (data.classGrowthData.classType != data.classType)
        {
            Debug.LogError(
                "ClassType của CharacterData không khớp với GrowthData!",
                this
            );
            return;
        }

        if (data.startingWeapon == null)
        {
            Debug.LogError(
                "CharacterData chưa được gán Starting Weapon!",
                this
            );
            return;
        }

        characterData = data;
        growthData = characterData.classGrowthData;

        spriteRenderer.sprite = characterData.characterSprite;

        // Base Stats
        baseMaxHP = characterData.maxHP;
        baseMoveSpeed = characterData.moveSpeed;
        baseDamage = characterData.baseDamage;
        baseAttackSpeed = 1f;
        basePickupRange = characterData.basePickupRange;

        baseCritChance = characterData.baseCritChance;
        baseCritDamage = Mathf.Max(1f, characterData.baseCritDamage);

        // Reset Level và Growth
        currentLevel = 1;

        growthMaxHP = 0f;
        growthMoveSpeed = 0f;
        growthDamage = 0f;
        growthAttackSpeed = 0f;

        // Reset Modifier
        modifiers.Clear();

        RecalculateFinalStats();

        health.SetMaxHP(MaxHP);
        movement.SetMoveSpeed(MoveSpeed);

        classHandler.Initialize(characterData);
        weaponInventory.Initialize(characterData);
    }

    // =========================================
    // MODIFIER CALCULATION
    // =========================================

    private void GetModifierTotals(
        StatType statType,
        out float flatBonus,
        out float percentMultiplier
    )
    {
        flatBonus = 0f;
        float totalPercentBonus = 0f;

        foreach (StatModifier modifier in modifiers)
        {
            if (modifier == null || modifier.statType != statType)
                continue;

            if (modifier.modifierType == StatModifierType.Flat)
            {
                flatBonus += modifier.value;
            }
            else if (modifier.modifierType == StatModifierType.Percent)
            {
                totalPercentBonus += modifier.value;
            }
        }

        // Cộng dồn % tuyến tính chống powercreep lãi kép
        percentMultiplier = Mathf.Max(0.01f, 1f + totalPercentBonus);
    }

    private float CalculateStat(
        float baseValue,
        float growthValue,
        float flatBonus,
        float percentMultiplier
    )
    {
        return (baseValue + growthValue + flatBonus) * percentMultiplier;
    }

    private float CalculateItemPriceDiscount()
    {
        float totalDiscount = 0f;

        foreach (StatModifier modifier in modifiers)
        {
            if (modifier == null)
                continue;

            if (modifier.statType != StatType.ItemPrice)
                continue;

            if (modifier.modifierType != StatModifierType.Percent)
                continue;

            totalDiscount += modifier.value;
        }

        return Mathf.Clamp(
            totalDiscount,
            0f,
            MAX_ITEM_PRICE_DISCOUNT
        );
    }

    private float CalculateXPGain()
    {
        float totalXPGain = 0f;

        foreach (StatModifier modifier in modifiers)
        {
            if (modifier == null)
                continue;

            if (modifier.statType != StatType.XPGain)
                continue;

            if (modifier.modifierType != StatModifierType.Percent)
                continue;

            totalXPGain += modifier.value;
        }

        return Mathf.Max(0f, totalXPGain);
    }

    // =========================================
    // RECALCULATE FINAL STATS
    // =========================================

    private void RecalculateFinalStats()
    {
        float flat;
        float percentMultiplier;

        // Max HP
        GetModifierTotals(
            StatType.MaxHP,
            out flat,
            out percentMultiplier
        );

        float calculatedMaxHP = CalculateStat(
            baseMaxHP,
            growthMaxHP,
            flat,
            percentMultiplier
        );

        MaxHP = Mathf.Max(1f, calculatedMaxHP);

        // Move Speed (MAX 150% tốc độ gốc)
        GetModifierTotals(
            StatType.MoveSpeed,
            out flat,
            out percentMultiplier
        );

        float clampedMoveMultiplier = Mathf.Min(
            percentMultiplier,
            MAX_MOVE_SPEED_MULTIPLIER
        );

        MoveSpeed = Mathf.Clamp(
            CalculateStat(
                baseMoveSpeed,
                growthMoveSpeed,
                flat,
                clampedMoveMultiplier
            ),
            0.5f,
            Mathf.Max(0.5f, baseMoveSpeed * MAX_MOVE_SPEED_MULTIPLIER)
        );

        // Character Damage
        GetModifierTotals(
            StatType.Damage,
            out flat,
            out percentMultiplier
        );

        DamageFlat = Mathf.Max(
            0f,
            baseDamage + growthDamage + flat
        );

        DamagePercentMultiplier = percentMultiplier;

        // Attack Speed (MAX 120%)
        GetModifierTotals(
            StatType.AttackSpeed,
            out flat,
            out percentMultiplier
        );

        AttackSpeedMultiplier = Mathf.Clamp(
            CalculateStat(
                baseAttackSpeed,
                growthAttackSpeed,
                flat,
                percentMultiplier
            ),
            0.1f,
            MAX_ATTACK_SPEED
        );

        // Character Range Bonus
        GetModifierTotals(
            StatType.Range,
            out flat,
            out percentMultiplier
        );

        RangeFlatBonus = flat;
        RangePercentMultiplier = percentMultiplier;

        // HP Regeneration
        GetModifierTotals(
            StatType.HPRegeneration,
            out flat,
            out percentMultiplier
        );

        HPRegeneration = CalculateStat(0f, 0f, flat, percentMultiplier);

        // Armor
        GetModifierTotals(
            StatType.Armor,
            out flat,
            out percentMultiplier
        );

        Armor = CalculateStat(0f, 0f, flat, percentMultiplier);

        // Dodge Chance (MAX 60%)
        GetModifierTotals(
            StatType.Dodge,
            out flat,
            out percentMultiplier
        );

        DodgeChance = Mathf.Clamp(
            CalculateStat(0f, 0f, flat, percentMultiplier),
            0f,
            MAX_DODGE_CHANCE
        );

        // Pickup Range
        GetModifierTotals(
            StatType.PickupRange,
            out flat,
            out percentMultiplier
        );

        PickupRange = Mathf.Clamp(
            CalculateStat(
                basePickupRange,
                0f,
                flat,
                percentMultiplier
            ),
            0f,
            MAX_PICKUP_RANGE
        );

        // Critical Chance (MAX 80%)
        GetModifierTotals(
            StatType.CritChance,
            out flat,
            out percentMultiplier
        );

        CritChance = Mathf.Clamp(
            CalculateStat(
                baseCritChance,
                0f,
                flat,
                percentMultiplier
            ),
            0f,
            MAX_CRIT_CHANCE
        );

        // Critical Damage (MAX 250%)
        GetModifierTotals(
            StatType.CritDamage,
            out flat,
            out percentMultiplier
        );

        CritDamageMultiplier = Mathf.Clamp(
            CalculateStat(
                baseCritDamage,
                0f,
                flat,
                percentMultiplier
            ),
            1f,
            MAX_CRIT_DAMAGE
        );

        // Luck
        GetModifierTotals(
            StatType.Luck,
            out flat,
            out percentMultiplier
        );

        Luck = Mathf.Max(
            0f,
            CalculateStat(0f, 0f, flat, percentMultiplier)
        );

        // Item Price Discount
        ItemPrice = CalculateItemPriceDiscount();

        // XP Gain
        XPGain = CalculateXPGain();

        // =====================================
        // UPDATE CONSUMERS
        // =====================================

        if (health != null && health.MaxHP > 0f)
        {
            health.UpdateMaxHP(MaxHP);
        }

        if (health != null)
        {
            health.UpdateSurvivalStats(
                HPRegeneration,
                Armor,
                DodgeChance
            );
        }

        if (movement != null)
        {
            movement.SetMoveSpeed(MoveSpeed);
        }

        if (pickupRangeCollector != null)
        {
            pickupRangeCollector.SetPickupRange(PickupRange);
        }

        OnStatsChanged?.Invoke();
    }

    // =========================================
    // MODIFIER MANAGEMENT
    // =========================================

    public void AddModifier(StatModifier modifier)
    {
        if (modifier == null)
        {
            Debug.LogWarning("Modifier không hợp lệ!", this);
            return;
        }

        modifiers.Add(modifier);
        RecalculateFinalStats();
    }

    public void RemoveModifiersBySource(string sourceId)
    {
        if (string.IsNullOrWhiteSpace(sourceId))
        {
            Debug.LogWarning("Source ID không hợp lệ!", this);
            return;
        }

        int removedCount = modifiers.RemoveAll(
            modifier =>
                modifier != null &&
                modifier.sourceId == sourceId
        );

        if (removedCount > 0)
        {
            RecalculateFinalStats();
        }
    }

    // =========================================
    // LEVEL GROWTH
    // =========================================

    public void ApplyLevelGrowth()
    {
        if (growthData == null)
        {
            Debug.LogError("GrowthData chưa được khởi tạo!", this);
            return;
        }

        currentLevel++;

        growthMaxHP += growthData.maxHPPerLevel;
        growthMoveSpeed += growthData.moveSpeedPerLevel;
        growthDamage += growthData.damagePerLevel;
        growthAttackSpeed += growthData.attackSpeedPercentPerLevel;

        RecalculateFinalStats();

        if (weaponInventory != null)
        {
            weaponInventory.SetWeaponLevel(currentLevel);
        }
    }
}