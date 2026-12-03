
using UnityEngine;

public class Stage2Test : MonoBehaviour
{
    [Header("Test Settings")]
    [SerializeField] private bool runOnStart = true;

    [Header("Character Prefab")]
    [SerializeField] private GameObject characterPrefab;

    [Header("Character Data - Assign Mage, Fighter, Shooter")]
    [SerializeField] private CharacterData[] characterDatas;

    private int passCount;
    private int failCount;
    private int skipCount;

    private void Start()
    {
        if (runOnStart)
        {
            RunAllTests();
        }
    }

    [ContextMenu("Run Stage 2 Tests")]
    public void RunAllTests()
    {
        passCount = 0;
        failCount = 0;
        skipCount = 0;

        Debug.Log("====================================");
        Debug.Log("STAGE 2 TEST START");
        Debug.Log("====================================");

        if (characterPrefab == null)
        {
            Fail("Character Prefab chưa được gán.");
            PrintSummary();
            return;
        }

        if (characterDatas == null || characterDatas.Length == 0)
        {
            Fail("Chưa gán CharacterData.");
            PrintSummary();
            return;
        }

        foreach (CharacterData data in characterDatas)
        {
            TestCharacter(data);
        }

        PrintSummary();
    }

    private void TestCharacter(CharacterData data)
    {
        Debug.Log("------------------------------------");

        if (data == null)
        {
            Fail("CharacterData bị null.");
            return;
        }

        Debug.Log($"TEST CHARACTER: {data.characterName}");

        // 1. Character Data Validation
        bool validGrowth =
            data.classGrowthData != null &&
            data.classGrowthData.classType == data.classType;

        Check(
            validGrowth,
            $"{data.characterName}: Class Growth Data hợp lệ."
        );

        bool validWeapon = data.startingWeapon != null;

        Check(
            validWeapon,
            $"{data.characterName}: Có Starting Weapon."
        );

        if (!validGrowth || !validWeapon)
        {
            Skip($"{data.characterName}: Không thể kiểm tra tiếp do Data không hợp lệ.");
            return;
        }

        if (data.startingWeapon.weaponPrefab == null)
        {
            Fail($"{data.characterName}: Weapon Prefab bị null.");
            return;
        }

        // 2. Class - Weapon Compatibility
        WeaponType expectedWeaponType;

        switch (data.classType)
        {
            case CharacterClassType.Mage:
                expectedWeaponType = WeaponType.Magic;
                break;

            case CharacterClassType.Fighter:
                expectedWeaponType = WeaponType.Melee;
                break;

            case CharacterClassType.Shooter:
                expectedWeaponType = WeaponType.Ranged;
                break;

            default:
                Fail($"{data.characterName}: Class không hợp lệ.");
                return;
        }

        Check(
            data.startingWeapon.weaponType == expectedWeaponType,
            $"{data.characterName}: Starting Weapon đúng loại."
        );

        // 3. Weapon Prefab Validation
        WeaponBase prefabWeapon =
            data.startingWeapon.weaponPrefab.GetComponent<WeaponBase>();

        Check(
            prefabWeapon != null,
            $"{data.characterName}: Weapon Prefab có WeaponBase."
        );

        if (prefabWeapon == null)
            return;

        // 4. Create temporary character
        GameObject testCharacter = Instantiate(characterPrefab);
        testCharacter.name = $"TEST_{data.characterName}";

        try
        {
            CharacterStats stats =
                testCharacter.GetComponent<CharacterStats>();

            CharacterMovement movement =
                testCharacter.GetComponent<CharacterMovement>();

            CharacterHealth health =
                testCharacter.GetComponent<CharacterHealth>();

            WeaponInventory inventory =
                testCharacter.GetComponent<WeaponInventory>();

            CharacterClassHandler classHandler =
                testCharacter.GetComponent<CharacterClassHandler>();

            SpriteRenderer spriteRenderer =
                testCharacter.GetComponent<SpriteRenderer>();

            Check(stats != null, "CharacterStats tồn tại.");
            Check(movement != null, "CharacterMovement tồn tại.");
            Check(health != null, "CharacterHealth tồn tại.");
            Check(inventory != null, "WeaponInventory tồn tại.");
            Check(classHandler != null, "CharacterClassHandler tồn tại.");
            Check(spriteRenderer != null, "SpriteRenderer tồn tại.");

            if (stats == null || movement == null ||
                health == null || inventory == null ||
                classHandler == null || spriteRenderer == null)
            {
                Skip("Không đủ component để kiểm tra nhân vật.");
                return;
            }

            // 5. Initialize Character
            stats.Initialize(data);

            Check(
                stats.Data == data,
                "CharacterStats nhận đúng CharacterData."
            );

            Check(
                stats.CurrentLevel == 1,
                "Character bắt đầu ở Level 1."
            );

            Check(
                Mathf.Approximately(stats.MaxHP, data.maxHP),
                "MaxHP khởi tạo đúng."
            );

            Check(
                Mathf.Approximately(stats.MoveSpeed, data.moveSpeed),
                "MoveSpeed khởi tạo đúng."
            );

            Check(
                Mathf.Approximately(health.MaxHP, stats.MaxHP),
                "CharacterHealth nhận đúng MaxHP."
            );

            Check(
                Mathf.Approximately(movement.MoveSpeed, stats.MoveSpeed),
                "CharacterMovement nhận đúng MoveSpeed."
            );

            Check(
                spriteRenderer.sprite == data.characterSprite,
                "SpriteRenderer nhận đúng Character Sprite."
            );

            // 6. Pickup Range
            PickupRangeCollector collector =
                testCharacter.GetComponentInChildren<PickupRangeCollector>(true);

            if (collector != null)
            {
                Check(
                    Mathf.Approximately(
                        collector.CurrentRange,
                        stats.PickupRange
                    ),
                    "Pickup Range được cập nhật."
                );
            }
            else
            {
                Skip("Không tìm thấy PickupRangeCollector trong Character Prefab.");
            }

            // 7. Weapon Inventory
            WeaponInstance weapon =
                inventory.EquippedWeaponInstance;

            Check(
                weapon != null,
                "Starting Weapon được trang bị."
            );

            if (weapon == null)
            {
                Skip("Không thể kiểm tra Weapon Runtime Stats.");
                return;
            }

            Check(
                weapon.weaponData == data.startingWeapon,
                "Weapon Inventory trang bị đúng Starting Weapon."
            );

            Check(
                weapon.level == 1,
                "Weapon bắt đầu ở Level 1."
            );

            Check(
                inventory.OwnedWeapons.Count == 1,
                "Inventory chỉ có Starting Weapon."
            );

            WeaponBase equippedWeapon =
                testCharacter.GetComponentInChildren<WeaponBase>(true);

            Check(
                equippedWeapon != null,
                "Weapon Instance có WeaponBase."
            );

            // 8. Save WeaponData values
            WeaponData weaponData = data.startingWeapon;

            float originalDamage = weaponData.damage;
            float originalCooldown = weaponData.attackCooldown;
            float originalRange = weaponData.attackRange;
            float originalGrowth = weaponData.baseDamageGrowth;
            float originalReduction = weaponData.damageGrowthReduction;
            float originalCooldownReduction = weaponData.cooldownReductionPerLevel;
            float originalRangeGrowth = weaponData.rangePerLevel;

            // 9. Add test modifiers
            stats.AddModifier(new StatModifier
            {
                statType = StatType.Damage,
                modifierType = StatModifierType.Flat,
                value = 2f,
                sourceId = "Stage2Test"
            });

            stats.AddModifier(new StatModifier
            {
                statType = StatType.Damage,
                modifierType = StatModifierType.Percent,
                value = 0.2f,
                sourceId = "Stage2Test"
            });

            stats.AddModifier(new StatModifier
            {
                statType = StatType.AttackSpeed,
                modifierType = StatModifierType.Percent,
                value = 0.25f,
                sourceId = "Stage2Test"
            });

            stats.AddModifier(new StatModifier
            {
                statType = StatType.Range,
                modifierType = StatModifierType.Flat,
                value = 1f,
                sourceId = "Stage2Test"
            });

            stats.AddModifier(new StatModifier
            {
                statType = StatType.Range,
                modifierType = StatModifierType.Percent,
                value = 0.5f,
                sourceId = "Stage2Test"
            });

            stats.AddModifier(new StatModifier
            {
                statType = StatType.CritChance,
                modifierType = StatModifierType.Flat,
                value = 0.05f,
                sourceId = "Stage2Test"
            });

            stats.AddModifier(new StatModifier
            {
                statType = StatType.CritDamage,
                modifierType = StatModifierType.Flat,
                value = 0.5f,
                sourceId = "Stage2Test"
            });

            stats.AddModifier(new StatModifier
            {
                statType = StatType.MaxHP,
                modifierType = StatModifierType.Flat,
                value = 10f,
                sourceId = "Stage2Test"
            });

            stats.AddModifier(new StatModifier
            {
                statType = StatType.ItemPrice,
                modifierType = StatModifierType.Percent,
                value = 0.1f,
                sourceId = "Stage2Test"
            });

            stats.AddModifier(new StatModifier
            {
                statType = StatType.XPGain,
                modifierType = StatModifierType.Percent,
                value = 0.1f,
                sourceId = "Stage2Test"
            });

            Check(
                Mathf.Approximately(stats.DamageFlat, data.baseDamage + 2f),
                "Damage Flat được tính đúng."
            );

            Check(
                Mathf.Approximately(stats.DamagePercentMultiplier, 1.2f),
                "Damage Percent được tính đúng."
            );

            Check(
                Mathf.Approximately(stats.AttackSpeedMultiplier, 1.25f),
                "Attack Speed Modifier được tính đúng."
            );

            Check(
                Mathf.Approximately(stats.RangeFlatBonus, 1f) &&
                Mathf.Approximately(stats.RangePercentMultiplier, 1.5f),
                "Range Flat và Percent được tính đúng."
            );

            Check(
                Mathf.Approximately(stats.CritChance, data.baseCritChance + 0.05f),
                "Critical Chance được tính đúng."
            );

            Check(
                Mathf.Approximately(stats.CritDamageMultiplier, data.baseCritDamage + 0.5f),
                "Critical Damage được tính đúng."
            );

            Check(
                Mathf.Approximately(stats.MaxHP, data.maxHP + 10f),
                "MaxHP nhận Modifier."
            );

            Check(
                Mathf.Approximately(stats.ItemPrice, 0.1f),
                "Item Price Discount được tính đúng."
            );

            Check(
                Mathf.Approximately(stats.XPGain, 0.1f),
                "XP Gain được tính đúng."
            );

            // 10. Weapon Runtime Stats - Level 1
            float expectedDamage =
                (weaponData.damage + stats.DamageFlat) *
                stats.DamagePercentMultiplier;

            float expectedCooldown = Mathf.Max(
                0.1f,
                weaponData.attackCooldown /
                stats.AttackSpeedMultiplier
            );

            float expectedRange =
                (weaponData.attackRange + stats.RangeFlatBonus) *
                stats.RangePercentMultiplier;

            Check(
                Mathf.Approximately(weapon.Damage, expectedDamage),
                "Weapon Damage Level 1 đúng."
            );

            Check(
                Mathf.Approximately(weapon.AttackCooldown, expectedCooldown),
                "Weapon Attack Cooldown Level 1 đúng."
            );

            Check(
                Mathf.Approximately(weapon.AttackRange, expectedRange),
                "Weapon Attack Range Level 1 đúng."
            );

            Check(
                Mathf.Approximately(weapon.CritChance, stats.CritChance),
                "Weapon Critical Chance đồng bộ."
            );

            Check(
                Mathf.Approximately(weapon.CritDamage, stats.CritDamageMultiplier),
                "Weapon Critical Damage đồng bộ."
            );

            // 11. Level Growth
            stats.ApplyLevelGrowth();

            Check(
                stats.CurrentLevel == 2,
                "Character tăng lên Level 2."
            );

            Check(
                weapon.level == 2,
                "Weapon tăng lên Level 2."
            );

            Check(
                stats.CurrentLevel == weapon.level,
                "Character Level và Weapon Level đồng bộ."
            );

            Check(
                Mathf.Approximately(
                    stats.MaxHP,
                    data.maxHP + 10f + data.classGrowthData.maxHPPerLevel
                ),
                "MaxHP nhận Growth khi lên Level."
            );

            Check(
                Mathf.Approximately(
                    stats.MoveSpeed,
                    data.moveSpeed + data.classGrowthData.moveSpeedPerLevel
                ),
                "MoveSpeed nhận Growth khi lên Level."
            );

            // 12. Diminishing Weapon Damage Growth
            float weaponDamageAtLevel2 =
                weaponData.damage + weaponData.baseDamageGrowth;

            float expectedLevel2Damage =
                (weaponDamageAtLevel2 + stats.DamageFlat) *
                stats.DamagePercentMultiplier;

            Check(
                Mathf.Approximately(weapon.Damage, expectedLevel2Damage),
                "Weapon Damage Growth Level 2 đúng."
            );

            // 13. Level 3
            stats.ApplyLevelGrowth();

            Check(
                stats.CurrentLevel == 3 &&
                weapon.level == 3,
                "Character và Weapon cùng đạt Level 3."
            );

            float weaponDamageAtLevel3 =
                weaponData.damage +
                weaponData.baseDamageGrowth +
                weaponData.baseDamageGrowth /
                (1f + weaponData.damageGrowthReduction);

            float expectedLevel3Damage =
                (weaponDamageAtLevel3 + stats.DamageFlat) *
                stats.DamagePercentMultiplier;

            Check(
                Mathf.Approximately(weapon.Damage, expectedLevel3Damage),
                "Weapon Damage Growth Level 3 đúng."
            );

            // 14. WeaponData Immutability
            Check(
                Mathf.Approximately(weaponData.damage, originalDamage) &&
                Mathf.Approximately(weaponData.attackCooldown, originalCooldown) &&
                Mathf.Approximately(weaponData.attackRange, originalRange) &&
                Mathf.Approximately(weaponData.baseDamageGrowth, originalGrowth) &&
                Mathf.Approximately(weaponData.damageGrowthReduction, originalReduction) &&
                Mathf.Approximately(weaponData.cooldownReductionPerLevel, originalCooldownReduction) &&
                Mathf.Approximately(weaponData.rangePerLevel, originalRangeGrowth),
                "WeaponData không bị thay đổi khi tăng Level."
            );

            // 15. Remove Test Modifiers
            stats.RemoveModifiersBySource("Stage2Test");

            float expectedDamageAfterRemoval =
                data.baseDamage +
                data.classGrowthData.damagePerLevel *
                (stats.CurrentLevel - 1);

            Check(
                Mathf.Approximately(
                    stats.DamageFlat,
                    expectedDamageAfterRemoval
                ),
                "RemoveModifiersBySource hoạt động đúng."
            );
        }
        catch (System.Exception exception)
        {
            Fail($"{data.characterName}: Exception - {exception.Message}");
        }
        finally
        {
            if (testCharacter != null)
            {
                testCharacter.SetActive(false);
                Destroy(testCharacter);
            }
        }
    }

    private void Check(bool condition, string message)
    {
        if (condition)
        {
            passCount++;
            Debug.Log($"<color=green>[PASS]</color> {message}");
        }
        else
        {
            failCount++;
            Debug.LogError($"[FAIL] {message}");
        }
    }

    private void Fail(string message)
    {
        failCount++;
        Debug.LogError($"[FAIL] {message}");
    }

    private void Skip(string message)
    {
        skipCount++;
        Debug.LogWarning($"[SKIP] {message}");
    }

    private void PrintSummary()
    {
        Debug.Log("====================================");
        Debug.Log("STAGE 2 TEST SUMMARY");
        Debug.Log($"PASS: {passCount}");
        Debug.Log($"FAIL: {failCount}");
        Debug.Log($"SKIP: {skipCount}");
        Debug.Log($"TOTAL: {passCount + failCount + skipCount}");

        if (failCount == 0 && skipCount == 0)
        {
            Debug.Log("<color=green>STAGE 2 TEST: ALL PASSED</color>");
        }
        else
        {
            Debug.LogWarning("STAGE 2 TEST: NOT FULLY PASSED");
        }

        Debug.Log("====================================");
    }
}
