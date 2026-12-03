
using System.Collections.Generic;
using UnityEngine;

public class EnemyRewardManager : MonoBehaviour
{
    [Header("Pickup Prefabs")]
    [SerializeField] private GameObject expOrbPrefab;
    [SerializeField] private GameObject goldPickupPrefab;
    [SerializeField] private GameObject cratePrefab;

    [Header("Spawn Offsets")]
    [SerializeField]
    private Vector2 expSpawnOffset =
        new Vector2(-0.2f, 0.15f);

    [SerializeField]
    private Vector2 goldSpawnOffset =
        new Vector2(0.2f, 0.15f);

    [SerializeField]
    private Vector2 crateSpawnOffset =
        new Vector2(0f, 0.3f);

    [Header("Luck Settings")]
    [Min(0f)]
    [SerializeField]
    private float luckDropBonusPerPoint = 1f;

    private readonly Dictionary<EnemyHealth, EnemyData>
        registeredEnemies =
        new Dictionary<EnemyHealth, EnemyData>();

    // =========================================
    // REGISTER ENEMY
    // =========================================

    public void RegisterEnemy(
        EnemyHealth enemyHealth,
        EnemyData enemyData)
    {
        if (enemyHealth == null || enemyData == null)
        {
            Debug.LogWarning(
                "Không thể đăng ký Enemy Reward vì dữ liệu không hợp lệ!",
                this
            );
            return;
        }

        UnregisterEnemy(enemyHealth);

        registeredEnemies.Add(enemyHealth, enemyData);

        enemyHealth.Died += HandleEnemyDied;

        Debug.Log(
            $"Đã đăng ký Reward cho Enemy: {enemyData.enemyName}",
            this
        );
    }

    // =========================================
    // UNREGISTER ENEMY
    // =========================================

    public void UnregisterEnemy(EnemyHealth enemyHealth)
    {
        if (enemyHealth == null)
            return;

        if (!registeredEnemies.ContainsKey(enemyHealth))
            return;

        enemyHealth.Died -= HandleEnemyDied;

        registeredEnemies.Remove(enemyHealth);
    }

    // =========================================
    // ENEMY DIED
    // =========================================

    private void HandleEnemyDied(EnemyHealth enemyHealth)
    {
        if (enemyHealth == null)
            return;

        if (!registeredEnemies.TryGetValue(
            enemyHealth,
            out EnemyData enemyData))
        {
            return;
        }

        Vector3 deathPosition = enemyHealth.transform.position;

        // Gỡ đăng ký trước khi tạo Reward.
        UnregisterEnemy(enemyHealth);

        Debug.Log(
            $"Enemy {enemyData.enemyName} đã chết. " +
            $"EXP: {enemyData.expReward} | " +
            $"Gold: {enemyData.goldReward} | " +
            $"Base Crate Drop Chance: {enemyData.crateDropChance}%",
            this
        );

        // Tạo EXP.
        SpawnPickup(
            expOrbPrefab,
            PickupType.Experience,
            enemyData.expReward,
            deathPosition,
            expSpawnOffset
        );

        // Tạo Gold.
        SpawnPickup(
            goldPickupPrefab,
            PickupType.Gold,
            enemyData.goldReward,
            deathPosition,
            goldSpawnOffset
        );

        // Kiểm tra và tạo Crate.
        TrySpawnCrate(
            enemyData,
            deathPosition
        );
    }

    // =========================================
    // GET PLAYER LUCK
    // =========================================

    private float GetPlayerLuck()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
            return 0f;

        CharacterStats characterStats =
            playerObject.GetComponent<CharacterStats>();

        if (characterStats == null)
            return 0f;

        return characterStats.Luck;
    }

    // =========================================
    // CRATE DROP
    // =========================================

    private void TrySpawnCrate(
        EnemyData enemyData,
        Vector3 deathPosition)
    {
        if (enemyData == null)
            return;

        float baseDropChance = Mathf.Clamp(
            enemyData.crateDropChance,
            0f,
            100f
        );

        // Lấy Luck hiện tại của Player.
        float playerLuck = GetPlayerLuck();

        // Tính phần trăm tăng thêm từ Luck.
        float luckBonus =
            playerLuck * luckDropBonusPerPoint;

        // Tỷ lệ cuối cùng không vượt quá 100%.
        float finalDropChance = Mathf.Clamp(
            baseDropChance + luckBonus,
            0f,
            100f
        );

        Debug.Log(
            $"[{enemyData.enemyName}] Crate Drop: " +
            $"Base {baseDropChance:F2}% + " +
            $"Luck Bonus {luckBonus:F2}% = " +
            $"{finalDropChance:F2}%",
            this
        );

        // 0%: Không bao giờ rơi.
        if (finalDropChance <= 0f)
            return;

        // 100%: Chắc chắn rơi.
        if (finalDropChance >= 100f)
        {
            SpawnCrate(deathPosition);
            return;
        }

        // Kiểm tra tỷ lệ ngẫu nhiên.
        float randomValue = Random.Range(0f, 100f);

        if (randomValue < finalDropChance)
        {
            SpawnCrate(deathPosition);
        }
        else
        {
            Debug.Log(
                $"{enemyData.enemyName} không rơi Crate. " +
                $"Random: {randomValue:F2} / " +
                $"Chance: {finalDropChance:F2}%",
                this
            );
        }
    }

    private void SpawnCrate(Vector3 spawnPosition)
    {
        if (cratePrefab == null)
        {
            Debug.LogWarning(
                "Chưa gán Crate Prefab trong EnemyRewardManager!",
                this
            );
            return;
        }

        GameObject crateObject = Instantiate(
            cratePrefab,
            spawnPosition + (Vector3)crateSpawnOffset,
            Quaternion.identity
        );

        Debug.Log(
            $"Đã tạo Crate tại vị trí: {crateObject.transform.position}",
            crateObject
        );
    }

    // =========================================
    // SPAWN PICKUP
    // =========================================

    private void SpawnPickup(
        GameObject prefab,
        PickupType pickupType,
        int amount,
        Vector3 spawnPosition,
        Vector2 offset)
    {
        // Không tạo vật phẩm nếu số lượng bằng 0.
        if (amount <= 0)
            return;

        if (prefab == null)
        {
            Debug.LogWarning(
                $"Chưa gán Prefab cho Pickup: {pickupType}",
                this
            );
            return;
        }

        GameObject pickupObject = Instantiate(
            prefab,
            spawnPosition + (Vector3)offset,
            Quaternion.identity
        );

        PickupItem pickupItem =
            pickupObject.GetComponent<PickupItem>();

        if (pickupItem == null)
        {
            Debug.LogError(
                $"Prefab {prefab.name} chưa có PickupItem!",
                pickupObject
            );

            Destroy(pickupObject);
            return;
        }

        pickupItem.Initialize(pickupType, amount);

        Debug.Log(
            $"Đã tạo Pickup: {pickupType} | Amount: {amount}",
            pickupObject
        );
    }

    // =========================================
    // CLEANUP
    // =========================================

    private void OnDisable()
    {
        foreach (KeyValuePair<EnemyHealth, EnemyData> pair
            in registeredEnemies)
        {
            if (pair.Key != null)
            {
                pair.Key.Died -= HandleEnemyDied;
            }
        }

        registeredEnemies.Clear();
    }
}
