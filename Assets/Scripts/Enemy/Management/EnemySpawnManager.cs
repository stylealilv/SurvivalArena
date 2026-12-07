using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private Transform player;
    [SerializeField] private EnemyRewardManager rewardManager;

    [Header("Spawn Position")]
    [SerializeField] private float minSpawnDistance = 8f;
    [SerializeField] private float maxSpawnDistance = 12f;

    [Header("Spawn Warning")]
    [SerializeField] private GameObject spawnWarningPrefab;
    [SerializeField] private float warningDuration = 1f;

    [Header("Spawn Parent (Optional)")]
    [SerializeField] private Transform enemyParent;

    private WaveData currentWaveData;

    // Lưu tất cả Coroutine của từng loại Enemy đang chạy song song
    private readonly List<Coroutine> activeSpawnCoroutines =
        new List<Coroutine>();

    private Coroutine bossSpawnCoroutine;
    private bool isSpawning;

    private readonly Dictionary<EnemySpawnEntry, int> spawnCounts =
        new Dictionary<EnemySpawnEntry, int>();

    private readonly List<GameObject> activeWarnings =
        new List<GameObject>();

    // =========================================
    // UNITY LIFECYCLE
    // =========================================

    private void OnEnable()
    {
        if (waveManager == null)
        {
            waveManager = FindFirstObjectByType<WaveManager>();
        }

        if (waveManager == null)
        {
            return;
        }

        if (rewardManager == null)
        {
            rewardManager =
                FindFirstObjectByType<EnemyRewardManager>();
        }

        waveManager.OnWaveStarted += HandleWaveStarted;
        waveManager.OnWaveEnded += HandleWaveEnded;
    }

    private void OnDisable()
    {
        if (waveManager != null)
        {
            waveManager.OnWaveStarted -= HandleWaveStarted;
            waveManager.OnWaveEnded -= HandleWaveEnded;
        }

        StopSpawning();
        ClearWarnings();
    }

    // =========================================
    // PLAYER
    // =========================================

    private void FindPlayer()
    {
        if (player != null)
            return;

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    // =========================================
    // WAVE EVENTS
    // =========================================

    private void HandleWaveStarted(
        WaveData data,
        int waveNumber)
    {
        if (data == null)
        {
            return;
        }

        StopSpawning();
        ClearWarnings();

        currentWaveData = data;
        spawnCounts.Clear();

        FindPlayer();

        if (player == null)
            return;

        isSpawning = true;

        // Khởi chạy Coroutine độc lập cho TỪNG loại Enemy trong WaveData
        if (data.spawnEntries != null)
        {
            foreach (EnemySpawnEntry entry in data.spawnEntries)
            {
                if (entry == null ||
                    entry.enemyPrefab == null ||
                    entry.enemyData == null ||
                    entry.spawnInterval <= 0f)
                {
                    continue;
                }

                Coroutine routine = StartCoroutine(SpawnEntryRoutine(entry));
                activeSpawnCoroutines.Add(routine);
            }
        }

        // Khởi chạy Coroutine riêng cho Boss nếu Wave này có Boss
        if (data.hasBoss)
        {
            if (data.bossEnemyPrefab == null || data.bossEnemyData == null)
            {
                Debug.LogError($"[Wave {waveNumber}] Đã bật Has Boss nhưng chưa gán Boss Enemy Prefab hoặc Boss Enemy Data!", data);
            }
            else
            {
                bossSpawnCoroutine = StartCoroutine(SpawnBossRoutine(data));
            }
        }
    }

    private void HandleWaveEnded(int waveNumber)
    {
        StopSpawning();
        ClearWarnings();
        DestroyAllEnemies();
    }

    // =========================================
    // INDEPENDENT ENTRY SPAWN ROUTINE
    // =========================================

    private IEnumerator SpawnEntryRoutine(EnemySpawnEntry entry)
    {
        if (entry.initialDelay > 0f)
        {
            yield return new WaitForSeconds(entry.initialDelay);
        }

        while (isSpawning)
        {
            if (!IsEntryAvailable(entry))
            {
                yield break;
            }

            if (player == null)
            {
                FindPlayer();
                if (player == null) yield break;
            }

            Vector2 spawnPosition = GetRandomSpawnPosition();
            GameObject warning = null;

            if (spawnWarningPrefab != null)
            {
                warning = Instantiate(
                    spawnWarningPrefab,
                    spawnPosition,
                    Quaternion.identity
                );

                activeWarnings.Add(warning);
            }

            if (warningDuration > 0f)
            {
                yield return new WaitForSeconds(warningDuration);
            }

            if (!isSpawning)
            {
                RemoveWarning(warning);
                yield break;
            }

            SpawnEnemy(entry, spawnPosition);
            RemoveWarning(warning);

            if (!IsEntryAvailable(entry))
            {
                yield break;
            }

            yield return new WaitForSeconds(entry.spawnInterval);
        }
    }

    private bool IsEntryAvailable(EnemySpawnEntry entry)
    {
        if (entry == null ||
            entry.enemyPrefab == null ||
            entry.enemyData == null)
        {
            return false;
        }

        int currentCount = 0;
        spawnCounts.TryGetValue(entry, out currentCount);

        if (entry.maxSpawnCount > 0 &&
            currentCount >= entry.maxSpawnCount)
        {
            return false;
        }

        return true;
    }

    // =========================================
    // BOSS SPAWN ROUTINE
    // =========================================

    private IEnumerator SpawnBossRoutine(WaveData data)
    {
        if (data.bossSpawnDelay > 0f)
        {
            yield return new WaitForSeconds(data.bossSpawnDelay);
        }

        if (!isSpawning || player == null)
        {
            bossSpawnCoroutine = null;
            yield break;
        }

        Vector2 spawnPosition = GetRandomSpawnPosition();
        GameObject warning = null;

        if (spawnWarningPrefab != null)
        {
            warning = Instantiate(
                spawnWarningPrefab,
                spawnPosition,
                Quaternion.identity
            );
            activeWarnings.Add(warning);
        }

        if (warningDuration > 0f)
        {
            yield return new WaitForSeconds(warningDuration);
        }

        if (!isSpawning)
        {
            RemoveWarning(warning);
            bossSpawnCoroutine = null;
            yield break;
        }

        SpawnBoss(data.bossEnemyPrefab, data.bossEnemyData, spawnPosition);
        RemoveWarning(warning);
        bossSpawnCoroutine = null;
    }

    private void SpawnBoss(
        Enemy bossPrefab,
        EnemyData bossData,
        Vector2 spawnPosition)
    {
        Enemy bossInstance = Instantiate(
            bossPrefab,
            spawnPosition,
            Quaternion.identity,
            enemyParent
        );

        if (bossInstance == null)
            return;

        bossInstance.Initialize(bossData, 1f);

        if (rewardManager != null)
        {
            rewardManager.RegisterEnemy(
                bossInstance.Health,
                bossData
            );
        }

        Debug.Log($"[Wave {waveManager.CurrentWaveNumber}] BOSS ĐÃ XUẤT HIỆN: {bossData.enemyName}!");
    }

    // =========================================
    // SPAWN POSITION
    // =========================================

    private Vector2 GetRandomSpawnPosition()
    {
        FindPlayer();

        if (player == null)
            return Vector2.zero;

        float angle = Random.Range(0f, 360f);
        float distance = Random.Range(
            minSpawnDistance,
            maxSpawnDistance
        );

        float angleInRadians = angle * Mathf.Deg2Rad;

        Vector2 direction = new Vector2(
            Mathf.Cos(angleInRadians),
            Mathf.Sin(angleInRadians)
        );

        return (Vector2)player.position +
               direction * distance;
    }

    // =========================================
    // SPAWN ENEMY
    // =========================================

    private void SpawnEnemy(
        EnemySpawnEntry entry,
        Vector2 spawnPosition)
    {
        if (!isSpawning ||
            entry == null ||
            entry.enemyPrefab == null ||
            entry.enemyData == null)
        {
            return;
        }

        Enemy newEnemy = Instantiate(
            entry.enemyPrefab,
            spawnPosition,
            Quaternion.identity,
            enemyParent
        );

        if (newEnemy == null)
        {
            return;
        }

        float hpMultiplier = waveManager != null
            ? waveManager.CurrentEnemyHPMultiplier
            : 1f;

        newEnemy.Initialize(entry.enemyData, hpMultiplier);

        if (rewardManager != null)
        {
            rewardManager.RegisterEnemy(
                newEnemy.Health,
                entry.enemyData
            );
        }

        int currentCount = 0;
        spawnCounts.TryGetValue(entry, out currentCount);
        spawnCounts[entry] = currentCount + 1;
    }

    // =========================================
    // STOP SPAWNING
    // =========================================

    private void StopSpawning()
    {
        isSpawning = false;

        foreach (Coroutine routine in activeSpawnCoroutines)
        {
            if (routine != null)
            {
                StopCoroutine(routine);
            }
        }
        activeSpawnCoroutines.Clear();

        if (bossSpawnCoroutine != null)
        {
            StopCoroutine(bossSpawnCoroutine);
            bossSpawnCoroutine = null;
        }
    }

    // =========================================
    // WARNING CLEANUP
    // =========================================

    private void RemoveWarning(GameObject warning)
    {
        if (warning == null)
            return;

        activeWarnings.Remove(warning);
        Destroy(warning);
    }

    private void ClearWarnings()
    {
        foreach (GameObject warning in activeWarnings)
        {
            if (warning != null)
            {
                Destroy(warning);
            }
        }

        activeWarnings.Clear();
    }

    // =========================================
    // ENEMY CLEANUP
    // =========================================

    private void DestroyAllEnemies()
    {
        Enemy[] allEnemies =
            FindObjectsByType<Enemy>(
                FindObjectsSortMode.None
            );

        foreach (Enemy enemy in allEnemies)
        {
            if (enemy == null)
                continue;

            if (rewardManager != null)
            {
                rewardManager.UnregisterEnemy(enemy.Health);
            }

            Destroy(enemy.gameObject);
        }
    }
}