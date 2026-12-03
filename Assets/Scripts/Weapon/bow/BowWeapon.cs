
using UnityEngine;

public class BowWeapon : WeaponBase
{
    [Header("Bow Attack")]
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float arrowSpeed = 6f;

    [Header("Special Attack")]
    [SerializeField] private int attacksBeforeSpecial = 6;
    [SerializeField] private int specialArrowCount = 5;
    [SerializeField] private float spreadAngle = 60f;
    [SerializeField] private float knockbackForce = 8f;

    private int attackCounter = 0;

    protected override void Attack()
    {
        EnemyHealth target = FindNearestEnemy();

        if (target == null) return;

        if (arrowPrefab == null)
        {
            Debug.LogError("Chưa gán Arrow Prefab!", this);
            return;
        }

        Vector3 spawnPosition = firePoint != null
            ? firePoint.position
            : transform.position;

        Collider2D targetCollider =
            target.GetComponentInChildren<Collider2D>();

        Vector2 targetCenter = targetCollider != null
            ? (Vector2)targetCollider.bounds.center
            : (Vector2)target.transform.position;

        Vector2 direction =
            (targetCenter - (Vector2)spawnPosition).normalized;

        attackCounter++;

        if (attackCounter >= attacksBeforeSpecial)
        {
            SpecialAttack(spawnPosition, direction);
            attackCounter = 0;
        }
        else
        {
            NormalAttack(spawnPosition, direction);
        }
    }

    private void NormalAttack(Vector2 spawnPosition, Vector2 direction)
    {
        SpawnArrow(spawnPosition, direction, false);
    }

    private void SpecialAttack(Vector2 spawnPosition, Vector2 direction)
    {
        float startAngle = -spreadAngle / 2f;

        float angleStep = specialArrowCount > 1
            ? spreadAngle / (specialArrowCount - 1)
            : 0f;

        for (int i = 0; i < specialArrowCount; i++)
        {
            float angle = startAngle + angleStep * i;

            Vector2 arrowDirection =
                Quaternion.Euler(0f, 0f, angle) * direction;

            SpawnArrow(spawnPosition, arrowDirection, true);
        }
    }

    private void SpawnArrow(
        Vector3 spawnPosition,
        Vector2 direction,
        bool isSpecial)
    {
        GameObject arrow = Instantiate(
            arrowPrefab,
            spawnPosition,
            Quaternion.identity
        );

        ArrowProjectile projectile =
            arrow.GetComponent<ArrowProjectile>();

        if (projectile != null)
        {
            projectile.Initialize(
                direction,
                CreateDamageInfo(),
                arrowSpeed,
                isSpecial,
                knockbackForce
            );
        }
        else
        {
            Debug.LogError("Arrow Prefab thiếu ArrowProjectile!", arrow);
            Destroy(arrow);
        }
    }

    private EnemyHealth FindNearestEnemy()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(
            transform.position,
            AttackRange
        );

        EnemyHealth nearestEnemy = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider2D col in colliders)
        {
            if (col == null) continue;

            EnemyHealth enemy = col.GetComponentInParent<EnemyHealth>();

            if (enemy == null)
                enemy = col.GetComponentInChildren<EnemyHealth>();

            if (enemy == null || !enemy.gameObject.activeInHierarchy)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, AttackRange);
    }
}
