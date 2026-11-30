
using UnityEngine;

public class MagicBookWeapon : WeaponBase
{
    [Header("Magic Attack")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float projectileSpeed = 8f;

    protected override void Attack()
    {
        EnemyHealth target = FindNearestEnemy();

        if (target == null) return;

        if (projectilePrefab == null)
        {
            Debug.LogError("Chưa gán Projectile Prefab!", this);
            return;
        }

        Vector3 spawnPosition = firePoint != null
            ? firePoint.position
            : transform.position;

        Vector2 direction =
            ((Vector2)target.transform.position -
             (Vector2)spawnPosition).normalized;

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
                Damage,
                projectileSpeed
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
            EnemyHealth enemy =
                col.GetComponentInParent<EnemyHealth>();

            if (enemy == null) continue;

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
        if (weaponInstance == null) return;

        Gizmos.color = Color.cyan;

        Gizmos.DrawWireSphere(
            transform.position,
            AttackRange
        );
    }
}
