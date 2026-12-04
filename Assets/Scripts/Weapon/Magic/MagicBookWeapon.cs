
using UnityEngine;

public class MagicBookWeapon : WeaponBase
{
    [Header("Magic Attack")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float projectileSpeed = 8f;

    [Header("Explosion Settings")]
    [SerializeField] private float explosionRadius = 1.5f;

    protected override void Attack()
    {
        EnemyHealth target = FindNearestEnemy();

        if (target == null)
            return;

        if (projectilePrefab == null)
        {
            Debug.LogError("Chưa gán Projectile Prefab!", this);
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

        GameObject projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity
        );

        MagicProjectile magicProjectile =
            projectile.GetComponent<MagicProjectile>();

        if (magicProjectile != null)
        {
            magicProjectile.Initialize(
                direction,
                CreateDamageInfo(),
                projectileSpeed,
                explosionRadius,
                target.transform,
                targetCollider
            );
        }
        else
        {
            Debug.LogError(
                "Projectile Prefab thiếu MagicProjectile!",
                projectile
            );

            Destroy(projectile);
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
            if (col == null)
                continue;

            EnemyHealth enemy =
                col.GetComponentInParent<EnemyHealth>();

            if (enemy == null)
                enemy = col.GetComponentInChildren<EnemyHealth>();

            if (enemy == null ||
                !enemy.gameObject.activeInHierarchy)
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
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, AttackRange);
    }
}
