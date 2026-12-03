
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class MagicProjectile : MonoBehaviour
{
    private Rigidbody2D rb;
    private Collider2D col;

    private Vector2 direction = Vector2.right;

    private WeaponDamageInfo damageInfo;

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
    }

    public void Initialize(
        Vector2 attackDirection,
        WeaponDamageInfo attackDamageInfo,
        float projectileSpeed,
        float radius
    )
    {
        direction = attackDirection.sqrMagnitude > 0.0001f
            ? attackDirection.normalized
            : Vector2.right;

        damageInfo = attackDamageInfo;
        speed = projectileSpeed;
        explosionRadius = radius;

        float angle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation =
            Quaternion.Euler(0f, 0f, angle);

        initialized = true;

        Destroy(gameObject, 5f);
    }

    private void FixedUpdate()
    {
        if (!initialized || exploded) return;

        rb.MovePosition(
            rb.position + direction * speed * Time.fixedDeltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!initialized || exploded) return;

        EnemyHealth enemy =
            collision.GetComponentInParent<EnemyHealth>();

        if (enemy == null)
            enemy = collision.GetComponentInChildren<EnemyHealth>();

        if (enemy == null) return;

        Explode();
    }

    private void Explode()
    {
        if (exploded) return;

        exploded = true;

        // Dừng viên đạn tại vị trí va chạm.
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        col.enabled = false;

        // Tìm tất cả Enemy trong vùng nổ.
        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position,
            explosionRadius
        );

        foreach (Collider2D hit in enemies)
        {
            if (hit == null) continue;

            EnemyHealth enemy =
                hit.GetComponentInParent<EnemyHealth>();

            if (enemy == null)
                enemy = hit.GetComponentInChildren<EnemyHealth>();

            if (enemy == null || !enemy.gameObject.activeInHierarchy)
                continue;

            // Mỗi Enemy tự kiểm tra Critical riêng.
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
