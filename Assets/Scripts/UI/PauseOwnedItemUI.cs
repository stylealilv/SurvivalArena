using System.Collections.Generic;
using UnityEngine;

public class PauseOwnedItemsUI : MonoBehaviour
{
    [Header("Owned Items UI")]
    [SerializeField] private Transform ownedItemsContainer;
    [SerializeField] private OwnedItemUI ownedItemPrefab;

    private PlayerItemInventory itemInventory;

    private void OnEnable()
    {
        FindInventoryIfNeeded();

        if (itemInventory != null)
        {
            itemInventory.OnInventoryChanged -= RefreshOwnedItems;
            itemInventory.OnInventoryChanged += RefreshOwnedItems;
        }

        RefreshOwnedItems();
    }

    private void OnDisable()
    {
        if (itemInventory != null)
        {
            itemInventory.OnInventoryChanged -= RefreshOwnedItems;
        }
    }

    private void FindInventoryIfNeeded()
    {
        if (itemInventory != null)
            return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            itemInventory = player.GetComponent<PlayerItemInventory>();
        }
    }

    public void RefreshOwnedItems()
    {
        if (ownedItemsContainer == null || ownedItemPrefab == null)
        {
            Debug.LogWarning("PauseOwnedItemsUI chưa gán Container hoặc Prefab!", this);
            return;
        }

        FindInventoryIfNeeded();
        if (itemInventory == null)
            return;

        // Xóa UI cũ
        foreach (Transform child in ownedItemsContainer)
        {
            Destroy(child.gameObject);
        }

        // Đếm số lượng từng loại Item (giống hệt ShopController)
        Dictionary<ItemData, int> itemCounts = new Dictionary<ItemData, int>();
        List<ItemData> itemOrder = new List<ItemData>();

        foreach (OwnedItemInstance ownedItem in itemInventory.OwnedItems)
        {
            if (ownedItem == null || ownedItem.ItemData == null)
                continue;

            ItemData item = ownedItem.ItemData;

            if (itemCounts.ContainsKey(item))
            {
                itemCounts[item]++;
            }
            else
            {
                itemCounts.Add(item, 1);
                itemOrder.Add(item);
            }
        }

        // Tạo một UI cho mỗi loại Item
        foreach (ItemData item in itemOrder)
        {
            OwnedItemUI ownedSlot = Instantiate(
                ownedItemPrefab,
                ownedItemsContainer
            );

            ownedSlot.Initialize(item, itemCounts[item]);
        }
    }
}