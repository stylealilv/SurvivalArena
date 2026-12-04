
using System.Collections.Generic;
using System.Text;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewItem",
    menuName = "Game/Items/Item Data"
)]
public class ItemData : ScriptableObject
{
    [Header("Basic Information")]
    [SerializeField] private string itemName;
    [SerializeField] private Sprite icon;

    [Header("Item Information")]
    [SerializeField] private ItemTier tier;

    [Header("Price")]
    [Min(0)]
    [SerializeField] private int buyPrice;

    [Min(0)]
    [SerializeField] private int sellPrice;

    [Header("Stat Bonuses")]
    [SerializeField]
    private List<ItemStatBonus> statBonuses =
        new List<ItemStatBonus>();

    public string ItemName => itemName;
    public Sprite Icon => icon;
    public ItemTier Tier => tier;

    public int BuyPrice => buyPrice;
    public int SellPrice => sellPrice;

    public IReadOnlyList<ItemStatBonus> StatBonuses => statBonuses;

    // Tạo Description tự động từ danh sách Stat Bonuses.
    public string GetFormattedDescription()
    {
        if (statBonuses == null || statBonuses.Count == 0)
        {
            return "No stat bonuses";
        }

        StringBuilder description = new StringBuilder();

        foreach (ItemStatBonus bonus in statBonuses)
        {
            if (bonus == null || Mathf.Approximately(bonus.value, 0f))
                continue;

            if (description.Length > 0)
                description.AppendLine();

            description.Append(FormatStatBonus(bonus));
        }

        return description.Length > 0
            ? description.ToString()
            : "No stat bonuses";
    }

    private string FormatStatBonus(ItemStatBonus bonus)
    {
        float value = bonus.value;
        string sign = value >= 0f ? "+" : "";

        // Một số Stat lưu giá trị dạng 0.05 = 5%.
        if (bonus.statType == StatType.Dodge ||
            bonus.statType == StatType.CritChance)
        {
            if (bonus.modifierType == StatModifierType.Flat)
            {
                return $"{sign}{value * 100f:0.#}% {GetStatName(bonus.statType)}";
            }
        }

        // Item Price và XP Gain là các chỉ số phần trăm.
        if (bonus.statType == StatType.ItemPrice)
        {
            return $"{sign}{value * 100f:0.#}% Item Price Discount";
        }

        if (bonus.statType == StatType.XPGain)
        {
            return $"{sign}{value * 100f:0.#}% XP Gain";
        }

        if (bonus.modifierType == StatModifierType.Percent)
        {
            return $"{sign}{value * 100f:0.#}% {GetStatName(bonus.statType)}";
        }

        return $"{sign}{value:0.##} {GetStatName(bonus.statType)}";
    }

    private string GetStatName(StatType statType)
    {
        switch (statType)
        {
            case StatType.MaxHP:
                return "Max HP";

            case StatType.HPRegeneration:
                return "HP Regeneration";

            case StatType.Armor:
                return "Armor";

            case StatType.Dodge:
                return "Dodge";

            case StatType.MoveSpeed:
                return "Move Speed";

            case StatType.PickupRange:
                return "Pickup Range";

            case StatType.Damage:
                return "Damage";

            case StatType.AttackSpeed:
                return "Attack Speed";

            case StatType.CritChance:
                return "Crit Chance";

            case StatType.CritDamage:
                return "Crit Damage";

            case StatType.Range:
                return "Range";

            case StatType.Luck:
                return "Luck";

            case StatType.ItemPrice:
                return "Item Price";

            case StatType.XPGain:
                return "XP Gain";

            default:
                return statType.ToString();
        }
    }
}
