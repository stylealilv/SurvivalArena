
using System;
using System.Collections;
using UnityEngine;

public enum PickupType
{
    Experience,
    Gold,
    Crate
}

public class PickupItem : MonoBehaviour
{
    [Header("Pickup Information")]
    [SerializeField] private PickupType pickupType;

    [Min(0)]
    [SerializeField] private int amount;

    [Header("Attraction Settings")]
    [SerializeField] private float attractionSpeed = 12f;
    [SerializeField] private float collectDistance = 0.2f;

    private bool isCollected;
    private bool isAttracting;

    private Coroutine attractionCoroutine;
    private Action onCollected;

    private Rigidbody2D rb;

    private RigidbodyType2D originalBodyType;
    private float originalGravityScale;
    private Vector2 originalVelocity;
    private bool hasSavedPhysics;

    public PickupType Type => pickupType;
    public int Amount => amount;
    public bool IsCollected => isCollected;
    public bool IsAttracting => isAttracting;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // =========================================
    // INITIALIZE
    // =========================================

    public void Initialize(PickupType type, int value)
    {
        pickupType = type;
        amount = Mathf.Max(0, value);
        isCollected = false;
        isAttracting = false;
    }

    // =========================================
    // PLAYER PICKUP
    // =========================================

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected)
            return;

        PlayerResourceStorage storage =
            other.GetComponentInParent<PlayerResourceStorage>();

        if (storage == null)
            return;

        Collect(storage);
    }

    // =========================================
    // ATTRACT TO PLAYER
    // =========================================

    public bool AttractTo(
        PlayerResourceStorage targetStorage,
        float speed,
        Action collectedCallback = null)
    {
        if (isCollected || isAttracting)
            return false;

        if (targetStorage == null)
            return false;

        isAttracting = true;
        onCollected = collectedCallback;

        attractionCoroutine = StartCoroutine(
            AttractRoutine(targetStorage, Mathf.Max(0.1f, speed))
        );

        return true;
    }

    private IEnumerator AttractRoutine(
        PlayerResourceStorage targetStorage,
        float speed)
    {
        // Lưu trạng thái vật lý ban đầu để khôi phục sau khi hút.
        if (rb != null)
        {
            originalBodyType = rb.bodyType;
            originalGravityScale = rb.gravityScale;
            originalVelocity = rb.linearVelocity;
            hasSavedPhysics = true;

            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = 0f;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        while (!isCollected && targetStorage != null)
        {
            Vector2 targetPosition = targetStorage.transform.position;

            Vector2 currentPosition = rb != null
                ? rb.position
                : (Vector2)transform.position;

            float distance = Vector2.Distance(
                currentPosition,
                targetPosition
            );

            if (distance <= collectDistance)
                break;

            Vector2 nextPosition = Vector2.MoveTowards(
                currentPosition,
                targetPosition,
                speed * Time.fixedDeltaTime
            );

            if (rb != null)
            {
                rb.MovePosition(nextPosition);
            }
            else
            {
                transform.position = nextPosition;
            }

            yield return new WaitForFixedUpdate();
        }

        // Nếu chưa được Trigger thu gom, tự thu gom khi đến nơi.
        if (!isCollected && targetStorage != null)
        {
            RestorePhysics();
            Collect(targetStorage);
        }

        attractionCoroutine = null;
    }

    private void RestorePhysics()
    {
        if (rb == null || !hasSavedPhysics)
            return;

        rb.bodyType = originalBodyType;
        rb.gravityScale = originalGravityScale;
        rb.linearVelocity = originalVelocity;

        hasSavedPhysics = false;
    }

    // =========================================
    // COLLECT
    // =========================================

    private void Collect(PlayerResourceStorage storage)
    {
        if (isCollected || storage == null)
            return;

        isCollected = true;
        isAttracting = false;

        switch (pickupType)
        {
            case PickupType.Experience:

                CharacterStats characterStats =
                    storage.GetComponent<CharacterStats>();

                float xpMultiplier = 1f;

                if (characterStats != null)
                {
                    xpMultiplier = 1f + characterStats.XPGain;
                }

                int finalExperience =
                    Mathf.CeilToInt(amount * xpMultiplier);

                storage.AddExperience(finalExperience);

                Debug.Log(
                    $"Nhặt EXP Orb | EXP gốc: {amount} | " +
                    $"XPGain: {(xpMultiplier - 1f) * 100f}% | " +
                    $"EXP nhận: {finalExperience}",
                    this
                );

                break;

            case PickupType.Gold:

                storage.AddGold(amount);

                break;

            case PickupType.Crate:

                storage.AddCrate();

                break;
        }

        Debug.Log(
            $"Player đã nhặt {pickupType}: " +
            (pickupType == PickupType.Crate ? 1 : amount),
            this
        );

        // Báo cho Controller biết vật phẩm đã được thu gom.
        Action callback = onCollected;
        onCollected = null;
        callback?.Invoke();

        Destroy(gameObject);
    }
}
