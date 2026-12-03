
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

    private Coroutine spawnCoroutine;
    private bool isSpawning;

    // Lưu số lần Spawn của từng loại Enemy trong Wave.
    private Dictionary<EnemySpawnEntry, int> spawnCounts =
        new Dictionary<EnemySpawnEntry, int>();

    // Lưu những Warning đang tồn tại trên bản đồ.
    private List<GameObject> activeWarnings =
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
            Debug.LogError("Không tìm thấy WaveManager!", this);
            return;
        }

        if (rewardManager == null)
        {
            rewardManager =
                FindFirstObjectByType<EnemyRewardManager>();
        }

        if (rewardManager == null)
        {
            Debug.LogError(
                "Không tìm thấy EnemyRewardManager!",
                this
            );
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
        else
        {
            Debug.LogError(
                "Không tìm thấy GameObject có Tag Player!",
                this
            );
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
            Debug.LogError("WaveData không hợp lệ!", this);
            return;
        }

        StopSpawning();
        ClearWarnings();

        currentWaveData = data;

        // Reset giới hạn Spawn cho Wave mới.
        spawnCounts.Clear();

        FindPlayer();

        if (player == null)
            return;

        isSpawning = true;

        Debug.Log(
            $"EnemySpawnManager bắt đầu Spawn Wave {waveNumber}"
        );

        spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    private void HandleWaveEnded(int waveNumber)
    {
        Debug.Log(
            $"Wave {waveNumber} kết thúc. " +
            "Bắt đầu dọn dẹp Enemy!"
        );

        // 1. Dừng mọi hoạt động Spawn.
        StopSpawning();

        // 2. Xóa Warning còn tồn tại.
        ClearWarnings();

        // 3. Xóa toàn bộ Enemy còn sống.
        DestroyAllEnemies();

        Debug.Log(
            $"Đã hoàn tất Enemy Cleanup tại Wave {waveNumber}!"
        );
    }

    // =========================================
    // SPAWN ROUTINE
    // =========================================

    private IEnumerator SpawnRoutine()
    {
        while (isSpawning)
        {
            EnemySpawnEntry selectedEntry =
                GetRandomEnemyEntry();

            if (selectedEntry == null)
            {
                Debug.LogWarning(
                    "Không còn Enemy hợp lệ để Spawn trong Wave này!",
                    this
                );

                isSpawning = false;
                spawnCoroutine = null;

                yield break;
            }

            Vector2 spawnPosition =
                GetRandomSpawnPosition();

            if (player == null)
            {
                isSpawning = false;
                spawnCoroutine = null;

                yield break;
            }

            // Tạo Warning.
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

            // Chờ Warning hiển thị.
            if (warningDuration > 0f)
            {
                yield return new WaitForSeconds(
                    warningDuration
                );
            }

            // Kiểm tra Wave có còn cho phép Spawn không.
            if (!isSpawning)
            {
                RemoveWarning(warning);
                spawnCoroutine = null;
                yield break;
            }

            // Spawn Enemy.
            SpawnEnemy(
                selectedEntry,
                spawnPosition
            );

            RemoveWarning(warning);

            // Chờ đến lần Spawn tiếp theo.
            if (currentWaveData == null)
            {
                isSpawning = false;
                spawnCoroutine = null;
                yield break;
            }

            yield return new WaitForSeconds(
                currentWaveData.spawnInterval
            );
        }

        spawnCoroutine = null;
    }

    // =========================================
    // RANDOM ENEMY
    // =========================================

    private EnemySpawnEntry GetRandomEnemyEntry()
    {
        if (currentWaveData == null ||
            currentWaveData.spawnEntries == null)
        {
            return null;
        }

        int totalWeight = 0;

        // Tính tổng Weight của Enemy hợp lệ.
        foreach (EnemySpawnEntry entry in currentWaveData.spawnEntries)
        {
            if (!IsEntryAvailable(entry))
                continue;

            totalWeight += entry.spawnWeight;
        }

        if (totalWeight <= 0)
            return null;

        int randomValue = Random.Range(0, totalWeight);
        int currentWeight = 0;

        foreach (EnemySpawnEntry entry in currentWaveData.spawnEntries)
        {
            if (!IsEntryAvailable(entry))
                continue;

            currentWeight += entry.spawnWeight;

            if (randomValue < currentWeight)
            {
                return entry;
            }
        }

        return null;
    }

    private bool IsEntryAvailable(EnemySpawnEntry entry)
    {
        if (entry == null ||
            entry.enemyPrefab == null ||
            entry.enemyData == null ||
            entry.spawnWeight <= 0)
        {
            return false;
        }

        int currentCount = 0;

        spawnCounts.TryGetValue(entry, out currentCount);

        // MaxSpawnCount = 0 nghĩa là không giới hạn.
        if (entry.maxSpawnCount > 0 &&
            currentCount >= entry.maxSpawnCount)
        {
            return false;
        }

        return true;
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
            Debug.LogError("Không thể tạo Enemy!", this);
            return;
        }

        // Khởi tạo dữ liệu Enemy.
        newEnemy.Initialize(entry.enemyData);

        // Đăng ký Enemy để nhận Reward khi bị tiêu diệt.
        if (rewardManager != null)
        {
            rewardManager.RegisterEnemy(
                newEnemy.Health,
                entry.enemyData
            );
        }

        // Cập nhật số lần Spawn.
        int currentCount = 0;

        spawnCounts.TryGetValue(entry, out currentCount);

        spawnCounts[entry] = currentCount + 1;

        Debug.Log(
            $"Spawn {entry.enemyData.enemyName}: " +
            $"{spawnCounts[entry]}/{entry.maxSpawnCount}"
        );
    }

    // =========================================
    // STOP SPAWNING
    // =========================================

    private void StopSpawning()
    {
        isSpawning = false;

        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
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

        int destroyedCount = 0;

        foreach (Enemy enemy in allEnemies)
        {
            if (enemy == null)
                continue;

            // Hủy đăng ký Reward trước khi xóa Enemy.
            // Enemy bị dọn cuối Wave không được rơi thưởng.
            if (rewardManager != null)
            {
                rewardManager.UnregisterEnemy(enemy.Health);
            }

            Destroy(enemy.gameObject);

            destroyedCount++;
        }

        Debug.Log(
            $"Đã xóa {destroyedCount} Enemy khỏi Scene!"
        );
    }
}
