using System.Collections.Generic;
using UnityEngine;

public class VictoryOwnedItemsUI : MonoBehaviour
{
    [SerializeField] private Transform ownedItemsContainer;
    [SerializeField] private OwnedItemUI ownedItemPrefab;

    private void OnEnable()
    {
        RefreshOwnedItems();
    }

    public void RefreshOwnedItems()
    {
        if (ownedItemsContainer == null || ownedItemPrefab == null) return;

        PlayerItemInventory inventory = FindFirstObjectByType<PlayerItemInventory>();
        if (inventory == null) return;

        foreach (Transform child in ownedItemsContainer)
            Destroy(child.gameObject);

        Dictionary<ItemData, int> itemCounts = new Dictionary<ItemData, int>();
        foreach (OwnedItemInstance ownedItem in inventory.OwnedItems)
        {
            if (ownedItem == null || ownedItem.ItemData == null) continue;

            if (itemCounts.ContainsKey(ownedItem.ItemData))
                itemCounts[ownedItem.ItemData]++;
            else
                itemCounts[ownedItem.ItemData] = 1;
        }

        foreach (var entry in itemCounts)
        {
            OwnedItemUI slot = Instantiate(ownedItemPrefab, ownedItemsContainer);
            slot.Initialize(entry.Key, entry.Value);
        }
    }
}