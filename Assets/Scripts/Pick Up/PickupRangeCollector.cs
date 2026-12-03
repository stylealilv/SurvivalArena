
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class PickupRangeCollector : MonoBehaviour
{
    [Header("Pickup Range Settings")]
    [SerializeField] private float maxPickupRange = 3f;

    private CircleCollider2D pickupCollider;

    public float CurrentRange { get; private set; }

    private void Awake()
    {
        pickupCollider = GetComponent<CircleCollider2D>();

        pickupCollider.isTrigger = true;
        pickupCollider.offset = Vector2.zero;
    }

    public void SetPickupRange(float newRange)
    {
        CurrentRange = Mathf.Clamp(
            newRange,
            0f,
            maxPickupRange
        );

        if (pickupCollider != null)
        {
            pickupCollider.radius = CurrentRange;
        }
    }
}
