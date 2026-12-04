
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class OwnedItemInstance
{
    [SerializeField] private ItemData itemData;
    [SerializeField] private string sourceId;

    public ItemData ItemData => itemData;
    public string SourceId => sourceId;

    public OwnedItemInstance(ItemData data, string id)
    {
        itemData = data;
        sourceId = id;
    }
}

[RequireComponent(typeof(CharacterStats))]
public class PlayerItemInventory : MonoBehaviour
{
    [Header("Inventory")]
    [SerializeField]
    private List<OwnedItemInstance> ownedItems =
        new List<OwnedItemInstance>();

    private CharacterStats characterStats;

    public IReadOnlyList<OwnedItemInstance> OwnedItems => ownedItems;

    public event Action OnInventoryChanged;

    private void Awake()
    {
        characterStats = GetComponent<CharacterStats>();
    }

    // =========================================
    // ADD ITEM
    // =========================================

    public bool AddItem(ItemData item)
    {
        if (item == null)
        {
            Debug.LogWarning("Item không hợp lệ!", this);
            return false;
        }

        if (characterStats == null)
        {
            characterStats = GetComponent<CharacterStats>();
        }

        if (characterStats == null)
        {
            Debug.LogError(
                "Không tìm thấy CharacterStats!",
                this
            );
            return false;
        }

        // Mỗi Item nhận được có một Source ID riêng.
        string sourceId = "Item_" + Guid.NewGuid().ToString("N");

        OwnedItemInstance ownedItem =
            new OwnedItemInstance(item, sourceId);

        ownedItems.Add(ownedItem);

        ApplyItemModifiers(ownedItem);

        OnInventoryChanged?.Invoke();

        Debug.Log(
            $"Đã nhận Item: {item.ItemName} | " +
            $"Inventory: {ownedItems.Count}"
        );

        return true;
    }

    // =========================================
    // APPLY ITEM MODIFIERS
    // =========================================

    private void ApplyItemModifiers(OwnedItemInstance ownedItem)
    {
        if (ownedItem == null || ownedItem.ItemData == null)
            return;

        foreach (ItemStatBonus bonus in ownedItem.ItemData.StatBonuses)
        {
            if (bonus == null)
                continue;

            StatModifier modifier =
                bonus.ToStatModifier(ownedItem.SourceId);

            characterStats.AddModifier(modifier);
        }
    }

    // =========================================
    // REMOVE ITEM
    // =========================================

    public bool RemoveItemAt(int index)
    {
        if (index < 0 || index >= ownedItems.Count)
        {
            Debug.LogWarning("Index Item không hợp lệ!", this);
            return false;
        }

        OwnedItemInstance ownedItem = ownedItems[index];

        // Gỡ tất cả chỉ số thuộc đúng Item này.
        characterStats.RemoveModifiersBySource(
            ownedItem.SourceId
        );

        ownedItems.RemoveAt(index);

        OnInventoryChanged?.Invoke();

        Debug.Log(
            $"Đã bỏ Item: {ownedItem.ItemData.ItemName}"
        );

        return true;
    }

    // =========================================
    // REAPPLY ITEM MODIFIERS
    // =========================================

    public void ReapplyAllItemModifiers()
    {
        if (characterStats == null)
            characterStats = GetComponent<CharacterStats>();

        if (characterStats == null)
        {
            Debug.LogError("Không tìm thấy CharacterStats!", this);
            return;
        }

        foreach (OwnedItemInstance ownedItem in ownedItems)
        {
            if (ownedItem == null)
                continue;

            // Xóa Modifier cũ để tránh cộng hai lần.
            characterStats.RemoveModifiersBySource(
                ownedItem.SourceId
            );

            ApplyItemModifiers(ownedItem);
        }

        OnInventoryChanged?.Invoke();
    }

    // =========================================
    // CLEAR INVENTORY
    // =========================================

    public void ClearInventory()
    {
        if (characterStats == null)
            characterStats = GetComponent<CharacterStats>();

        foreach (OwnedItemInstance ownedItem in ownedItems)
        {
            if (ownedItem == null)
                continue;

            characterStats.RemoveModifiersBySource(
                ownedItem.SourceId
            );
        }

        ownedItems.Clear();

        OnInventoryChanged?.Invoke();

        Debug.Log("Đã xóa toàn bộ Item trong Inventory.");
    }
}
