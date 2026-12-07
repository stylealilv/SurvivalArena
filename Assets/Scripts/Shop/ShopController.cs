using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopController : MonoBehaviour
{
    [Header("Shop UI")]
    [SerializeField] private Transform shopItemsContainer;
    [SerializeField] private ShopItemUI shopItemPrefab;

    [Header("Owned Items UI")]
    [SerializeField] private Transform ownedItemsContainer;
    [SerializeField] private OwnedItemUI ownedItemPrefab;

    [Header("Item Database")]
    [SerializeField] private ItemDatabase itemDatabase;
    [SerializeField] private ItemRewardGenerator itemRewardGenerator;

    [Header("Shop Settings")]
    [SerializeField] private int shopSlotCount = 3;

    [Tooltip("Tỷ lệ tăng giá đồ mỗi khi qua 1 Wave (vd: 0.15 = +15% giá mỗi Wave)")]
    [Min(0f)]
    [SerializeField] private float priceIncreasePerWave = 0.15f;

    [Header("Gold UI")]
    [SerializeField] private TMP_Text goldText;

    [Header("Roll UI")]
    [SerializeField] private Button rollButton;
    [SerializeField] private TMP_Text rollText;
    [SerializeField] private int baseRollCost = 1;
    [SerializeField] private int rollCostIncreasePerWave = 2;

    [Header("Wave Manager")]
    [SerializeField] private WaveManager waveManager;

    private int currentWave = 1;
    private int currentRollCost;

    private PlayerResourceStorage resourceStorage;
    private PlayerItemInventory itemInventory;

    private readonly List<ShopItemUI> shopSlots = new List<ShopItemUI>();
    private readonly List<ItemData> slotItems = new List<ItemData>();
    private readonly List<bool> lockedSlots = new List<bool>();

    private int lastDisplayedGold = -1;
    private bool hasInitialized = false;

    private void OnEnable()
    {
        if (waveManager == null)
            waveManager = FindFirstObjectByType<WaveManager>();

        if (waveManager != null)
        {
            waveManager.OnWaveStarted -= HandleWaveStarted;
            waveManager.OnWaveStarted += HandleWaveStarted;

            waveManager.OnShopStarted -= HandleShopStarted;
            waveManager.OnShopStarted += HandleShopStarted;

            int waveNumber = Mathf.Max(1, waveManager.CurrentWaveNumber);
            UpdateRollCostForWave(waveNumber);
        }
        else
        {
            UpdateRollCostForWave(1);
        }

        if (hasInitialized)
        {
            RefreshShop();
        }
    }

    private void Start()
    {
        FindPlayerReferences();

        if (resourceStorage == null || itemInventory == null)
        {
            Debug.LogError("ShopController không tìm thấy PlayerResourceStorage hoặc PlayerItemInventory!", this);
            return;
        }

        if (rollButton != null)
            rollButton.onClick.AddListener(RollShopItems);

        itemInventory.OnInventoryChanged += RefreshOwnedItems;

        CreateShopSlots();
        RefreshShop();
        RefreshOwnedItems();
        UpdateGoldDisplay();

        hasInitialized = true;
    }

    private void Update()
    {
        if (resourceStorage == null)
            return;

        if (lastDisplayedGold != resourceStorage.CurrentGold)
            UpdateGoldDisplay();
    }

    private void OnDisable()
    {
        if (waveManager != null)
        {
            waveManager.OnWaveStarted -= HandleWaveStarted;
            waveManager.OnShopStarted -= HandleShopStarted;
        }
    }

    private void OnDestroy()
    {
        if (itemInventory != null)
            itemInventory.OnInventoryChanged -= RefreshOwnedItems;

        if (rollButton != null)
            rollButton.onClick.RemoveListener(RollShopItems);
    }

    // Tính giá mua thực tế của Item theo Wave hiện tại
    public int GetAdjustedItemPrice(ItemData item)
    {
        if (item == null)
            return 0;

        int wave = waveManager != null ? Mathf.Max(1, waveManager.CurrentWaveNumber) : currentWave;
        float multiplier = 1f + Mathf.Max(0, wave - 1) * priceIncreasePerWave;
        return Mathf.Max(1, Mathf.RoundToInt(item.BuyPrice * multiplier));
    }

    private void HandleWaveStarted(WaveData data, int waveNumber)
    {
        UpdateRollCostForWave(waveNumber);
    }

    private void HandleShopStarted(int waveNumber)
    {
        UpdateRollCostForWave(waveNumber);
        RefreshShop();
    }

    private void UpdateRollCostForWave(int waveNumber)
    {
        currentWave = Mathf.Max(1, waveNumber);
        currentRollCost = baseRollCost + (currentWave - 1) * rollCostIncreasePerWave;
        UpdateRollButtonText();
    }

    private void FindPlayerReferences()
    {
        PlayerItemInventory inv = FindFirstObjectByType<PlayerItemInventory>();
        if (inv != null)
        {
            itemInventory = inv;
            resourceStorage = inv.GetComponent<PlayerResourceStorage>();
            return;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            resourceStorage = player.GetComponent<PlayerResourceStorage>();
            itemInventory = player.GetComponent<PlayerItemInventory>();
        }
    }

    private void CreateShopSlots()
    {
        if (shopItemsContainer == null || shopItemPrefab == null)
            return;

        if (shopSlots.Count > 0)
            return;

        for (int i = 0; i < shopSlotCount; i++)
        {
            ShopItemUI slot = Instantiate(shopItemPrefab, shopItemsContainer);
            shopSlots.Add(slot);
            slotItems.Add(null);
            lockedSlots.Add(false);
        }
    }

    public void RefreshShop()
    {
        if (shopSlots.Count == 0)
            CreateShopSlots();

        for (int i = 0; i < shopSlots.Count; i++)
        {
            // Nếu ô đang bị khóa: giữ nguyên Item nhưng vẫn cập nhật lại giá theo Wave mới
            if (lockedSlots[i] && slotItems[i] != null)
            {
                InitializeShopSlot(i);
                continue;
            }

            ItemData newItem = GetRandomItem();
            slotItems[i] = newItem;
            lockedSlots[i] = false;

            InitializeShopSlot(i);
        }
    }

    private ItemData GetRandomItem()
    {
        if (itemRewardGenerator == null)
            itemRewardGenerator = FindFirstObjectByType<ItemRewardGenerator>(FindObjectsInactive.Include);

        if (itemRewardGenerator != null)
        {
            int waveNumber = waveManager != null ? Mathf.Max(1, waveManager.CurrentWaveNumber) : currentWave;
            ItemData generated = itemRewardGenerator.GenerateRandomItem(waveNumber);
            if (generated != null)
                return generated;
        }

        if (itemDatabase == null)
            return null;

        List<ItemData> validItems = new List<ItemData>();
        foreach (ItemData item in itemDatabase.AllItems)
        {
            if (item != null)
                validItems.Add(item);
        }

        if (validItems.Count == 0)
            return null;

        return validItems[Random.Range(0, validItems.Count)];
    }

    private void InitializeShopSlot(int index)
    {
        ItemData item = slotItems[index];

        if (item == null)
        {
            shopSlots[index].SetInteractable(false);
            return;
        }

        int adjustedPrice = GetAdjustedItemPrice(item);

        shopSlots[index].Initialize(
            item,
            lockedSlots[index],
            (selectedItem) => BuyItem(index, selectedItem),
            (isLocked) => SetSlotLocked(index, isLocked),
            adjustedPrice
        );

        shopSlots[index].SetInteractable(true);
    }

    private void SetSlotLocked(int index, bool isLocked)
    {
        if (index < 0 || index >= lockedSlots.Count)
            return;

        lockedSlots[index] = isLocked;
    }

    private void BuyItem(int index, ItemData item)
    {
        if (item == null || resourceStorage == null || itemInventory == null)
            return;

        if (index < 0 || index >= slotItems.Count || slotItems[index] != item)
            return;

        int price = GetAdjustedItemPrice(item);

        if (!resourceStorage.SpendGold(price))
        {
            Debug.Log("Không đủ Gold để mua Item!");
            return;
        }

        if (!itemInventory.AddItem(item))
        {
            resourceStorage.AddGold(price);
            Debug.LogWarning("Mua Item thất bại, Gold đã được hoàn lại!");
            return;
        }

        Debug.Log($"Đã mua {item.ItemName} (Wave {currentWave}) với giá {price} Gold.");

        lockedSlots[index] = false;
        slotItems[index] = GetRandomItem();

        InitializeShopSlot(index);
        RefreshOwnedItems();
        UpdateGoldDisplay();
    }

    private void RollShopItems()
    {
        if (resourceStorage == null)
            return;

        bool hasUnlockedSlot = false;
        foreach (bool isLocked in lockedSlots)
        {
            if (!isLocked)
            {
                hasUnlockedSlot = true;
                break;
            }
        }

        if (!hasUnlockedSlot)
            return;

        if (!resourceStorage.SpendGold(currentRollCost))
            return;

        RefreshShop();
        UpdateGoldDisplay();
    }

    private void UpdateGoldDisplay()
    {
        if (resourceStorage == null || goldText == null)
            return;

        goldText.text = resourceStorage.CurrentGold.ToString();
        lastDisplayedGold = resourceStorage.CurrentGold;
    }

    private void UpdateRollButtonText()
    {
        if (rollText == null)
            return;

        rollText.text = $"ROLL - {currentRollCost} GOLD";
    }

    private void RefreshOwnedItems()
    {
        if (itemInventory == null || ownedItemsContainer == null || ownedItemPrefab == null)
            return;

        foreach (Transform child in ownedItemsContainer)
        {
            Destroy(child.gameObject);
        }

        Dictionary<ItemData, int> itemCounts = new Dictionary<ItemData, int>();

        foreach (OwnedItemInstance ownedItem in itemInventory.OwnedItems)
        {
            if (ownedItem == null || ownedItem.ItemData == null)
                continue;

            ItemData item = ownedItem.ItemData;
            if (itemCounts.ContainsKey(item))
                itemCounts[item]++;
            else
                itemCounts.Add(item, 1);
        }

        foreach (KeyValuePair<ItemData, int> entry in itemCounts)
        {
            OwnedItemUI ownedSlot = Instantiate(ownedItemPrefab, ownedItemsContainer);
            ownedSlot.Initialize(entry.Key, entry.Value);
        }
    }
}