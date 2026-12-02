
using UnityEngine;

public class EnemyHealerBehavior : EnemyBehavior
{
    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 8f;

    [Header("Healing Settings")]
    [SerializeField] private float healRange = 1.5f;
    [SerializeField] private float healAmount = 5f;
    [SerializeField] private float healInterval = 2f;

    private EnemyHealth targetHealth;

    private float nextTargetSearchTime;
    private float nextHealTime;

    private const float SEARCH_INTERVAL = 0.5f;

    public override void Initialize(Enemy owner)
    {
        base.Initialize(owner);

        targetHealth = null;
        nextTargetSearchTime = 0f;
        nextHealTime = 0f;
    }

    public override void TickFixedUpdate()
    {
        if (enemy == null)
            return;

        // Tìm mục tiêu mới khi cần thiết.
        if (targetHealth == null ||
            targetHealth.IsDead ||
            targetHealth.CurrentHP >= targetHealth.MaxHP)
        {
            if (Time.time >= nextTargetSearchTime)
            {
                FindTarget();
                nextTargetSearchTime = Time.time + SEARCH_INTERVAL;
            }
        }

        // Không có mục tiêu thì đứng yên.
        if (targetHealth == null)
        {
            enemy.Rigidbody.linearVelocity = Vector2.zero;
            return;
        }

        // Tính khoảng cách đến đồng minh.
        Vector2 targetPosition = targetHealth.transform.position;

        Vector2 direction =
            targetPosition - enemy.Rigidbody.position;

        float distance = direction.magnitude;

        // Nếu chưa đủ gần thì di chuyển đến mục tiêu.
        if (distance > healRange)
        {
            direction.Normalize();

            enemy.Rigidbody.linearVelocity =
                direction * enemy.MoveSpeed;

            return;
        }

        // Đã vào phạm vi hồi máu.
        enemy.Rigidbody.linearVelocity = Vector2.zero;

        // Hồi máu theo chu kỳ.
        if (Time.time >= nextHealTime)
        {
            targetHealth.Heal(healAmount);

            nextHealTime = Time.time + healInterval;

            Debug.Log("Healer đã hồi máu cho đồng minh!");
        }
    }

    private void FindTarget()
    {
        targetHealth = null;

        EnemyHealth[] allEnemies =
            FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);

        float closestDistance = detectionRange;

        foreach (EnemyHealth candidate in allEnemies)
        {
            // Không tự hồi máu cho chính mình.
            if (candidate == enemy.Health)
                continue;

            // Bỏ qua Enemy đã chết hoặc đầy HP.
            if (candidate.IsDead ||
                candidate.CurrentHP >= candidate.MaxHP)
            {
                continue;
            }

            float distance = Vector2.Distance(
                enemy.Rigidbody.position,
                candidate.transform.position
            );

            // Chọn đồng minh gần nhất đang bị mất HP.
            if (distance < closestDistance)
            {
                closestDistance = distance;
                targetHealth = candidate;
            }
        }
    }

    public override void StopBehavior()
    {
        if (enemy != null)
        {
            enemy.Rigidbody.linearVelocity = Vector2.zero;
        }
    }
}
