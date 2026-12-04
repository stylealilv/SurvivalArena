
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class MagicProjectile : MonoBehaviour
{
    private Rigidbody2D rb;
    private Collider2D col;

    private Vector2 direction = Vector2.right;

    private WeaponDamageInfo damageInfo;

    private Transform targetTransform;
    private Collider2D targetCollider;

    private float speed;
    private float explosionRadius;

    private bool initialized;
    private bool exploded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        col.isTrigger = true;

        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    public void Initialize(
        Vector2 attackDirection,
        WeaponDamageInfo attackDamageInfo,
        float projectileSpeed,
        float radius,
        Transform target,
        Collider2D targetHitbox
    )
    {
        direction = attackDirection.sqrMagnitude > 0.0001f
            ? attackDirection.normalized
            : Vector2.right;

        damageInfo = attackDamageInfo;
        speed = projectileSpeed;
        explosionRadius = radius;

        targetTransform = target;
        targetCollider = targetHitbox;

        UpdateRotation();

        initialized = true;

        Destroy(gameObject, 5f);
    }

    private void FixedUpdate()
    {
        if (!initialized || exploded)
            return;

        UpdateTargetDirection();

        float distance = speed * Time.fixedDeltaTime;

        // Kiểm tra va chạm trên toàn bộ quãng đường sắp di chuyển.
        if (CheckEnemyAlongPath(distance))
            return;

        Vector2 nextPosition =
            rb.position + direction * distance;

        rb.MovePosition(nextPosition);
    }

    private void UpdateTargetDirection()
    {
        if (targetTransform == null ||
            !targetTransform.gameObject.activeInHierarchy)
        {
            return;
        }

        Vector2 targetPosition;

        if (targetCollider != null &&
            targetCollider.enabled &&
            targetCollider.gameObject.activeInHierarchy)
        {
            targetPosition = targetCollider.bounds.center;
        }
        else
        {
            targetPosition = targetTransform.position;
        }

        Vector2 desiredDirection =
            targetPosition - rb.position;

        if (desiredDirection.sqrMagnitude > 0.0001f)
        {
            direction = desiredDirection.normalized;
            UpdateRotation();
        }
    }

    private void UpdateRotation()
    {
        float angle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation =
            Quaternion.Euler(0f, 0f, angle);
    }

    private bool CheckEnemyAlongPath(float distance)
    {
        // Kiểm tra Enemy đang chồng lên vị trí hiện tại.
        Collider2D[] overlappingEnemies =
            Physics2D.OverlapCircleAll(
                rb.position,
                GetCastRadius()
            );

        foreach (Collider2D hit in overlappingEnemies)
        {
            EnemyHealth enemy = GetEnemyHealth(hit);

            if (enemy != null)
            {
                Explode();
                return true;
            }
        }

        // Quét va chạm trên đoạn đường sắp di chuyển.
        RaycastHit2D[] hits = Physics2D.CircleCastAll(
            rb.position,
            GetCastRadius(),
            direction,
            distance
        );

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null)
                continue;

            EnemyHealth enemy = GetEnemyHealth(hit.collider);

            if (enemy == null)
                continue;

            // Đưa projectile đến vị trí va chạm.
            rb.position = hit.centroid;

            Explode();
            return true;
        }

        return false;
    }

    private float GetCastRadius()
    {
        return Mathf.Max(
            col.bounds.extents.x,
            col.bounds.extents.y
        );
    }

    private EnemyHealth GetEnemyHealth(Collider2D hit)
    {
        if (hit == null)
            return null;

        EnemyHealth enemy =
            hit.GetComponentInParent<EnemyHealth>();

        if (enemy == null)
        {
            enemy = hit.GetComponentInChildren<EnemyHealth>();
        }

        if (enemy == null ||
            !enemy.gameObject.activeInHierarchy)
        {
            return null;
        }

        return enemy;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!initialized || exploded)
            return;

        EnemyHealth enemy = GetEnemyHealth(collision);

        if (enemy == null)
            return;

        Explode();
    }

    private void Explode()
    {
        if (exploded)
            return;

        exploded = true;

        rb.simulated = false;
        col.enabled = false;

        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position,
            explosionRadius
        );

        foreach (Collider2D hit in enemies)
        {
            if (hit == null)
                continue;

            EnemyHealth enemy = GetEnemyHealth(hit);

            if (enemy == null)
                continue;

            bool isCritical;

            float finalDamage = damageInfo.RollDamage(
                out isCritical
            );

            enemy.TakeDamage(finalDamage);

            Debug.Log(
                $"Magic Book gây {finalDamage} Damage | " +
                $"Critical: {isCritical}",
                enemy
            );
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;

        Gizmos.DrawWireSphere(
            transform.position,
            explosionRadius
        );
    }
}
