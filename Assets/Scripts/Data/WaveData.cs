using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EnemySpawnEntry
{
    [Header("Enemy References")]
    public Enemy enemyPrefab;
    public EnemyData enemyData;

    [Header("Independent Spawn Settings")]
    [Tooltip("Thời gian giữa các lần sinh của RIÊNG loại quái này (giây)")]
    [Min(0.1f)]
    public float spawnInterval = 1.5f;

    [Tooltip("Độ trễ trước khi loại quái này bắt đầu xuất hiện trong Wave (giây)")]
    [Min(0f)]
    public float initialDelay = 0f;

    [Tooltip("0 = Không giới hạn số lần Spawn trong Wave")]
    [Min(0)]
    public int maxSpawnCount = 0;
}

[CreateAssetMenu(fileName = "NewWaveData", menuName = "Wave/WaveData")]
public class WaveData : ScriptableObject
{
    [Header("Wave Settings")]
    [Min(1f)]
    public float waveDuration = 20f;

    [Header("Available Enemies (Mỗi loại chạy bộ đếm riêng)")]
    public List<EnemySpawnEntry> spawnEntries =
        new List<EnemySpawnEntry>();

    [Header("Boss Settings (Optional)")]
    [Tooltip("Bật lên ở Wave muốn thả Boss (vd: Wave 5)")]
    public bool hasBoss = false;

    public Enemy bossEnemyPrefab;
    public EnemyData bossEnemyData;

    [Tooltip("Thời gian chờ (giây) từ lúc bắt đầu Wave đến khi thả Boss")]
    [Min(0f)]
    public float bossSpawnDelay = 10f;

    [Header("Wave Fixed Multipliers")]
    [Tooltip("Hệ số nhân máu cố định cho quái trong Wave này (1.0 = 100% máu gốc)")]
    [Min(0.1f)]
    public float enemyHPMultiplier = 1f;
}