using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class ArrowProjectile : MonoBehaviour
{
    private Rigidbody2D rb;
    private Collider2D col;

    private Vector2 direction;

    private WeaponDamageInfo damageInfo;

    private float speed;
    private float knockbackForce;

    private bool isSpecial;
    private bool initialized;
    private bool hasHit;

    [Header("Arrow Settings")]
    [SerializeField] private float rotationOffset = 0f;
    [SerializeField] private float lifetime = 5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;

        col.isTrigger = true;
    }

    public void Initialize(
        Vector2 attackDirection,
        WeaponDamageInfo attackDamageInfo,
        float projectileSpeed,
        bool special,
        float knockback)
    {
        direction = attackDirection.sqrMagnitude > 0.0001f
            ? attackDirection.normalized
            : Vector2.right;

        damageInfo = attackDamageInfo;
        speed = projectileSpeed;
        isSpecial = special;
        knockbackForce = knockback;

        float angle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(
            0f, 0f, angle + rotationOffset
        );

        initialized = true;

        Destroy(gameObject, lifetime);
    }

    private void FixedUpdate()
    {
        if (!initialized || hasHit) return;

        rb.MovePosition(
            rb.position + direction * speed * Time.fixedDeltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!initialized || hasHit) return;

        EnemyHealth enemy =
            collision.GetComponentInParent<EnemyHealth>();

        if (enemy == null)
            enemy = collision.GetComponentInChildren<EnemyHealth>();

        if (enemy == null) return;

        hasHit = true;

        // Chỉ mũi tên đặc biệt mới gây Knockback.
        if (isSpecial)
        {
            Enemy enemyController =
                enemy.GetComponent<Enemy>();

            if (enemyController == null)
            {
                enemyController = enemy.GetComponentInParent<Enemy>();
            }

            if (enemyController != null)
            {
                enemyController.ApplyKnockback(
                    direction,
                    knockbackForce
                );
            }
            else
            {
                Debug.LogWarning(
                    "Không tìm thấy Enemy script để xử lý Knockback!",
                    enemy
                );
            }
        }

        // Kiểm tra Critical khi mũi tên trúng Enemy.
        bool isCritical;

        float finalDamage = damageInfo.RollDamage(
            out isCritical
        );

        // Gây sát thương kèm trạng thái chí mạng.
        enemy.TakeDamage(finalDamage, isCritical);

        Debug.Log(
            $"Arrow gây {finalDamage} Damage | " +
            $"Critical: {isCritical} | " +
            $"Special: {isSpecial}",
            enemy
        );

        // Hủy mũi tên sau khi va chạm.
        col.enabled = false;
        rb.simulated = false;

        Destroy(gameObject);
    }
}