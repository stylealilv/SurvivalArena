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

        // Wave 1 - 2: Common 75%, Uncommon 22%, Rare 3%
        if (wave <= 2)
        {
            if (roll < 75) return ItemTier.Common;
            if (roll < 97) return ItemTier.Uncommon;
            return ItemTier.Rare;
        }

        // Wave 3 - 6: Common 55%, Uncommon 30%, Rare 15% (Chưa có Epic/Legendary)
        if (wave <= 6)
        {
            if (roll < 55) return ItemTier.Common;
            if (roll < 85) return ItemTier.Uncommon;
            return ItemTier.Rare;
        }

        // Wave 7 - 8: Common 35%, Uncommon 30%, Rare 20%, Epic 10%, Legendary 5%
        if (wave <= 8)
        {
            if (roll < 35) return ItemTier.Common;
            if (roll < 65) return ItemTier.Uncommon;
            if (roll < 85) return ItemTier.Rare;
            if (roll < 95) return ItemTier.Epic;      // 85..94 -> 10%
            return ItemTier.Legendary;                // 95..99 -> 5%
        }

        // Wave 9 - 10: Common 25%, Uncommon 25%, Rare 20%, Epic 20%, Legendary 10%
        if (wave <= 10)
        {
            if (roll < 25) return ItemTier.Common;
            if (roll < 50) return ItemTier.Uncommon;
            if (roll < 70) return ItemTier.Rare;
            if (roll < 90) return ItemTier.Epic;      // 70..89 -> 20%
            return ItemTier.Legendary;                // 90..99 -> 10%
        }

        // Sau Wave 10 (nếu mở rộng thêm wave)
        if (roll < 20) return ItemTier.Common;
        if (roll < 40) return ItemTier.Uncommon;
        if (roll < 65) return ItemTier.Rare;
        if (roll < 87) return ItemTier.Epic;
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