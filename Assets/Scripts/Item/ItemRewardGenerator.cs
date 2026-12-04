
using System.Collections.Generic;
using UnityEngine;

public class ItemRewardGenerator : MonoBehaviour
{
    [Header("Database")]
    [SerializeField] private ItemDatabase itemDatabase;

    public ItemData GenerateRandomItem(int currentWave)
    {
        if (itemDatabase == null)
        {
            Debug.LogError("ItemDatabase chưa được gán!");
            return null;
        }

        ItemTier selectedTier = GetRandomTier(currentWave);

        List<ItemData> candidates =
            itemDatabase.GetItemsByTier(selectedTier);

        // Nếu tier được chọn chưa có Item,
        // thử lấy Item ở tier khác đang có dữ liệu.
        if (candidates.Count == 0)
        {
            candidates = GetAllAvailableItems();
        }

        if (candidates.Count == 0)
        {
            Debug.LogError("ItemDatabase hiện chưa có Item nào!");
            return null;
        }

        int randomIndex = Random.Range(0, candidates.Count);
        ItemData selectedItem = candidates[randomIndex];

        Debug.Log(
            $"Generated Item: {selectedItem.ItemName} | " +
            $"Tier: {selectedItem.Tier} | Wave: {currentWave}"
        );

        return selectedItem;
    }

    private ItemTier GetRandomTier(int wave)
    {
        int roll = Random.Range(0, 100);

        if (wave <= 2)
        {
            if (roll < 75) return ItemTier.Common;
            if (roll < 97) return ItemTier.Uncommon;
            return ItemTier.Rare;
        }

        if (wave <= 5)
        {
            if (roll < 60) return ItemTier.Common;
            if (roll < 90) return ItemTier.Uncommon;
            return ItemTier.Epic;
        }

        if (wave <= 10)
        {
            if (roll < 45) return ItemTier.Common;
            if (roll < 77) return ItemTier.Uncommon;
            if (roll < 94) return ItemTier.Rare;
            return ItemTier.Legendary;
        }

        if (wave <= 15)
        {
            if (roll < 30) return ItemTier.Common;
            if (roll < 60) return ItemTier.Uncommon;
            if (roll < 83) return ItemTier.Rare;
            if (roll < 95) return ItemTier.Epic;
            return ItemTier.Legendary;
        }

        if (roll < 20) return ItemTier.Common;
        if (roll < 45) return ItemTier.Uncommon;
        if (roll < 70) return ItemTier.Rare;
        if (roll < 88) return ItemTier.Epic;

        return ItemTier.Legendary;
    }

    private List<ItemData> GetAllAvailableItems()
    {
        List<ItemData> result = new List<ItemData>();

        foreach (ItemData item in itemDatabase.AllItems)
        {
            if (item != null)
            {
                result.Add(item);
            }
        }

        return result;
    }
}
