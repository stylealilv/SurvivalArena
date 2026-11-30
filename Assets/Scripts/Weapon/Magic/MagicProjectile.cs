
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MagicProjectile : MonoBehaviour
{
    private Rigidbody2D rb;

    private Vector2 direction;
    private float damage;
    private float speed;

    private bool initialized = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(
        Vector2 attackDirection,
        float attackDamage,
        float projectileSpeed)
    {
        direction = attackDirection.normalized;
        damage = attackDamage;
        speed = projectileSpeed;

        initialized = true;

        // Tự hủy sau 5 giây nếu không trúng Enemy
        Destroy(gameObject, 5f);
    }

    private void FixedUpdate()
    {
        if (!initialized) return;

        rb.MovePosition(
            rb.position + direction * speed * Time.fixedDeltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!initialized) return;

        EnemyHealth enemy =
            collision.GetComponentInParent<EnemyHealth>();

        if (enemy == null) return;

        enemy.TakeDamage(damage);

        Destroy(gameObject);
    }
}
