
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ItemDatabase",
    menuName = "Game/Items/Item Database"
)]
public class ItemDatabase : ScriptableObject
{
    [SerializeField] private List<ItemData> allItems = new List<ItemData>();

    public List<ItemData> AllItems => allItems;

    public List<ItemData> GetItemsByTier(ItemTier tier)
    {
        List<ItemData> result = new List<ItemData>();

        foreach (ItemData item in allItems)
        {
            if (item != null && item.Tier == tier)
            {
                result.Add(item);
            }
        }

        return result;
    }
}
