
using UnityEngine;

public class EnemySpawnerBehavior : EnemyBehavior
{
    [Header("Spawn Settings")]
    [SerializeField] private Enemy babyAlienPrefab;
    [SerializeField] private EnemyData babyAlienData;

    [Header("Spawn Amount")]
    [SerializeField] private int childCount = 5;
    [SerializeField] private float spawnRadius = 1.5f;

    private bool hasSpawnedChildren;
    private EnemyHealth subscribedHealth;

    public override void Initialize(Enemy owner)
    {
        base.Initialize(owner);

        if (enemy == null || enemy.Health == null)
        {
            Debug.LogError("Spawner không tìm thấy EnemyHealth!", this);
            return;
        }

        if (subscribedHealth != null)
        {
            subscribedHealth.Died -= OnSpawnerDied;
        }

        subscribedHealth = enemy.Health;
        subscribedHealth.Died += OnSpawnerDied;
    }

    public override void TickFixedUpdate()
    {
        if (enemy == null)
            return;

        Transform player = enemy.PlayerTransform;

        if (player == null)
        {
            enemy.Rigidbody.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction =
            ((Vector2)player.position - enemy.Rigidbody.position).normalized;

        enemy.Rigidbody.linearVelocity =
            direction * enemy.MoveSpeed;
    }

    private void OnSpawnerDied(EnemyHealth health)
    {
        if (hasSpawnedChildren)
            return;

        hasSpawnedChildren = true;

        SpawnBabyAliens();
    }

    private void SpawnBabyAliens()
    {
        if (babyAlienPrefab == null || babyAlienData == null)
        {
            Debug.LogError("Chưa gán BabyAlien Prefab hoặc Data!", this);
            return;
        }

        float startAngle = Random.Range(0f, 360f);

        for (int i = 0; i < childCount; i++)
        {
            float angle = startAngle + i * (360f / childCount);
            float angleInRadians = angle * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(
                Mathf.Cos(angleInRadians),
                Mathf.Sin(angleInRadians)
            );

            Vector2 spawnPosition =
                (Vector2)transform.position + direction * spawnRadius;

            Enemy child = Instantiate(
                babyAlienPrefab,
                spawnPosition,
                Quaternion.identity
            );

            child.Initialize(babyAlienData);
        }

        Debug.Log($"Spawner đã tạo {childCount} BabyAlien!", this);
    }

    public override void StopBehavior()
    {
        if (enemy != null)
        {
            enemy.Rigidbody.linearVelocity = Vector2.zero;
        }
    }

    private void OnDestroy()
    {
        if (subscribedHealth != null)
        {
            subscribedHealth.Died -= OnSpawnerDied;
        }
    }
}
