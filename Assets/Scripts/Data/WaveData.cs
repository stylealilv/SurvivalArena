
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EnemySpawnEntry
{
    [Header("Enemy References")]
    public Enemy enemyPrefab;
    public EnemyData enemyData;

    [Header("Spawn Settings")]
    [Min(1)]
    public int spawnWeight = 1;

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

    [Min(0.1f)]
    public float spawnInterval = 2f;

    [Header("Available Enemies")]
    public List<EnemySpawnEntry> spawnEntries =
        new List<EnemySpawnEntry>();
}
