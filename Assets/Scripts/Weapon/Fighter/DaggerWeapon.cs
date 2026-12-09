using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class DaggerWeapon : WeaponBase
{
    [Header("Throw Settings")]
    [SerializeField] private float throwSpeed = 16f;
    [SerializeField] private float returnSpeed = 20f;

    [Header("Idle Settings")]
    [SerializeField] private float idleSideOffset = 0.5f;

    [Header("Hit Detection")]
    [SerializeField] private float hitRadius = 0.1f;

    private Collider2D daggerCollider;
    private Rigidbody2D rb;

    private Transform holderParent;

    private Vector3 restLocalPosition;
    private Quaternion restLocalRotation;
    private Vector3 restLocalScale;

    private bool isThrowing;
    private bool isReturning;

    private Vector2 throwDirection;

    private readonly HashSet<EnemyHealth> hitEnemies =
        new HashSet<EnemyHealth>();

    private void Awake()
    {
        daggerCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();

        daggerCollider.isTrigger = true;
        daggerCollider.enabled = false;

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    private void Start()
    {
        CacheRestTransform();
    }

    private void CacheRestTransform()
    {
        if (holderParent != null) return;

        holderParent = transform.parent;

        if (holderParent == null) return;

        restLocalPosition = transform.localPosition;
        restLocalRotation = transform.localRotation;
        restLocalScale = transform.localScale;
    }

    protected override void Update()
    {
        if (isThrowing) return;

        CacheRestTransform();

        UpdateIdlePosition();
        AimAtNearestEnemy();

        base.Update();
    }

    // =========================
    // IDLE POSITION
    // =========================

    private void UpdateIdlePosition()
    {
        if (holderParent == null) return;

        float facingDirection =
            holderParent.lossyScale.x >= 0f ? 1f : -1f;

        transform.localPosition = new Vector3(
            Mathf.Abs(restLocalPosition.x) * facingDirection,
            restLocalPosition.y,
            restLocalPosition.z
        );
    }

    // =========================
    // AIM AT ENEMY
    // =========================

    private void AimAtNearestEnemy()
    {
        EnemyHealth target = FindNearestEnemy();

        if (target == null)
        {
            float facingDirection =
                holderParent.lossyScale.x >= 0f ? 1f : -1f;

            transform.localRotation =
                Quaternion.Euler(
                    0f,
                    0f,
                    facingDirection > 0f ? 0f : 180f
                );

            return;
        }

        Vector2 direction =
            GetEnemyCenter(target) - (Vector2)transform.position;

        if (direction.sqrMagnitude < 0.0001f)
            return;

        direction.Normalize();

        float angle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg
            + 90f;

        transform.rotation =
            Quaternion.Euler(0f, 0f, angle);
    }

    // =========================
    // ATTACK
    // =========================

    protected override void Attack()
    {
        if (isThrowing) return;

        EnemyHealth target = FindNearestEnemy();

        if (target == null) return;

        // Lấy hướng mũi dao tại thời điểm tấn công.
        throwDirection = -transform.up;

        if (throwDirection.sqrMagnitude < 0.0001f)
            return;

        throwDirection.Normalize();

        // Lưu Damage và Critical Stats cho lượt ném này.
        WeaponDamageInfo damageInfo = CreateDamageInfo();

        StartCoroutine(
            ThrowAndReturnRoutine(damageInfo)
        );
    }

    // =========================
    // THROW AND RETURN
    // =========================

    private IEnumerator ThrowAndReturnRoutine(
        WeaponDamageInfo damageInfo
    )
    {
        isThrowing = true;
        isReturning = false;

        hitEnemies.Clear();

        if (holderParent == null)
        {
            Debug.LogError("Dagger không có WeaponHolder!", this);

            isThrowing = false;
            yield break;
        }

        Vector2 startPosition = transform.position;

        float maxDistance = Mathf.Max(0.1f, AttackRange);

        transform.SetParent(null, true);

        daggerCollider.enabled = true;

        // THROW TO MAX RANGE
        float traveledDistance = 0f;

        while (traveledDistance < maxDistance)
        {
            float step = Mathf.Min(
                throwSpeed * Time.deltaTime,
                maxDistance - traveledDistance
            );

            Vector2 movement = throwDirection * step;

            CheckEnemiesOnPath(
                transform.position,
                movement,
                damageInfo
            );

            transform.position += (Vector3)movement;

            traveledDistance += step;

            yield return null;
        }

        // RETURN
        isReturning = true;

        daggerCollider.enabled = false;

        while (true)
        {
            if (holderParent == null)
                break;

            Vector3 returnTarget =
                holderParent.TransformPoint(restLocalPosition);

            Vector2 toHolder =
                (Vector2)returnTarget - (Vector2)transform.position;

            if (toHolder.magnitude <= 0.1f)
                break;

            transform.position = Vector2.MoveTowards(
                transform.position,
                returnTarget,
                returnSpeed * Time.deltaTime
            );

            yield return null;
        }

        if (holderParent != null)
        {
            transform.SetParent(holderParent, false);

            transform.localPosition = restLocalPosition;
            transform.localRotation = restLocalRotation;
            transform.localScale = restLocalScale;
        }

        daggerCollider.enabled = false;

        isReturning = false;
        isThrowing = false;
    }

    // =========================
    // CHECK ENEMIES ON PATH
    // =========================

    private void CheckEnemiesOnPath(
        Vector2 startPosition,
        Vector2 movement,
        WeaponDamageInfo damageInfo
    )
    {
        if (movement.sqrMagnitude < 0.000001f)
            return;

        float distance = movement.magnitude;

        Vector2 direction = movement.normalized;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            startPosition + movement * 0.5f,
            hitRadius + distance * 0.5f
        );

        foreach (Collider2D hit in hits)
        {
            if (hit == null) continue;

            EnemyHealth enemy =
                hit.GetComponentInParent<EnemyHealth>();

            if (enemy == null)
            {
                enemy = hit.GetComponentInChildren<EnemyHealth>();
            }

            if (enemy == null) continue;

            if (!enemy.gameObject.activeInHierarchy)
                continue;

            Vector2 enemyPosition = hit.bounds.ClosestPoint(
                startPosition + movement * 0.5f
            );

            Vector2 segmentStart = startPosition;
            Vector2 segmentEnd = startPosition + movement;

            Vector2 closestPoint = GetClosestPointOnSegment(
                enemyPosition,
                segmentStart,
                segmentEnd
            );

            float distanceToPath =
                Vector2.Distance(enemyPosition, closestPoint);

            if (distanceToPath > hitRadius + hit.bounds.extents.magnitude)
                continue;

            // Mỗi Enemy chỉ nhận sát thương một lần mỗi lượt ném.
            if (!hitEnemies.Add(enemy))
                continue;

            // Mỗi Enemy có một lần kiểm tra Critical riêng.
            bool isCritical;

            float finalDamage = damageInfo.RollDamage(
                out isCritical
            );

            enemy.TakeDamage(finalDamage, isCritical);

            Debug.Log(
                $"Dagger gây {finalDamage} Damage | " +
                $"Critical: {isCritical}",
                enemy
            );
        }
    }

    private Vector2 GetClosestPointOnSegment(
        Vector2 point,
        Vector2 start,
        Vector2 end
    )
    {
        Vector2 segment = end - start;

        float lengthSquared = segment.sqrMagnitude;

        if (lengthSquared < 0.000001f)
            return start;

        float t = Vector2.Dot(point - start, segment) / lengthSquared;

        t = Mathf.Clamp01(t);

        return start + segment * t;
    }

    // =========================
    // FIND NEAREST ENEMY
    // =========================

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

            EnemyHealth enemy =
                col.GetComponentInParent<EnemyHealth>();

            if (enemy == null)
            {
                enemy = col.GetComponentInChildren<EnemyHealth>();
            }

            if (enemy == null) continue;

            if (!enemy.gameObject.activeInHierarchy)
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

    // =========================
    // GET ENEMY CENTER
    // =========================

    private Vector2 GetEnemyCenter(EnemyHealth target)
    {
        Collider2D targetCollider =
            target.GetComponentInChildren<Collider2D>();

        return targetCollider != null
            ? (Vector2)targetCollider.bounds.center
            : (Vector2)target.transform.position;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            AttackRange
        );
    }
}