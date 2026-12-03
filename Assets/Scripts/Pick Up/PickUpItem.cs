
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

    private bool isCollected;

    public PickupType Type => pickupType;
    public int Amount => amount;

    // =========================================
    // INITIALIZE
    // =========================================

    public void Initialize(PickupType type, int value)
    {
        pickupType = type;
        amount = Mathf.Max(0, value);
        isCollected = false;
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
    // COLLECT
    // =========================================

    private void Collect(PlayerResourceStorage storage)
    {
        if (isCollected || storage == null)
            return;

        isCollected = true;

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

        Destroy(gameObject);
    }
}
