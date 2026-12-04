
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

    [Header("Shop Settings")]
    [SerializeField] private int shopSlotCount = 3;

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

    private readonly List<ShopItemUI> shopSlots =
        new List<ShopItemUI>();

    private readonly List<ItemData> slotItems =
        new List<ItemData>();

    private readonly List<bool> lockedSlots =
        new List<bool>();

    private int lastDisplayedGold = -1;

    // =========================================
    // UNITY LIFECYCLE
    // =========================================

    private void OnEnable()
    {
        // Tìm WaveManager nếu chưa được gán trong Inspector
        if (waveManager == null)
            waveManager = FindObjectOfType<WaveManager>();

        if (waveManager != null)
        {
            waveManager.OnWaveStarted += HandleWaveStarted;

            // Đồng bộ Wave hiện tại khi Shop được bật
            int waveNumber = Mathf.Max(
                1,
                waveManager.CurrentWaveNumber
            );

            UpdateRollCostForWave(waveNumber);
        }
        else
        {
            UpdateRollCostForWave(1);

            Debug.LogWarning(
                "ShopController không tìm thấy WaveManager!",
                this
            );
        }
    }

    private void Start()
    {
        FindPlayerReferences();

        if (resourceStorage == null || itemInventory == null)
        {
            Debug.LogError(
                "ShopController không tìm thấy PlayerResourceStorage hoặc PlayerItemInventory!",
                this
            );

            return;
        }

        if (rollButton != null)
            rollButton.onClick.AddListener(RollShopItems);

        itemInventory.OnInventoryChanged += RefreshOwnedItems;

        CreateShopSlots();
        RefreshShop();
        RefreshOwnedItems();
        UpdateGoldDisplay();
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
            waveManager.OnWaveStarted -= HandleWaveStarted;
    }

    private void OnDestroy()
    {
        if (itemInventory != null)
            itemInventory.OnInventoryChanged -= RefreshOwnedItems;

        if (rollButton != null)
            rollButton.onClick.RemoveListener(RollShopItems);
    }

    // =========================================
    // WAVE CONNECTION
    // =========================================

    private void HandleWaveStarted(WaveData data, int waveNumber)
    {
        UpdateRollCostForWave(waveNumber);
    }

    private void UpdateRollCostForWave(int waveNumber)
    {
        currentWave = Mathf.Max(1, waveNumber);

        currentRollCost =
            baseRollCost +
            (currentWave - 1) * rollCostIncreasePerWave;

        UpdateRollButtonText();

        Debug.Log(
            $"Wave {currentWave} | Roll Cost: {currentRollCost} Gold"
        );
    }

    // =========================================
    // FIND PLAYER
    // =========================================

    private void FindPlayerReferences()
    {
        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogError(
                "Không tìm thấy GameObject có tag Player!",
                this
            );

            return;
        }

        resourceStorage =
            player.GetComponent<PlayerResourceStorage>();

        itemInventory =
            player.GetComponent<PlayerItemInventory>();
    }

    // =========================================
    // CREATE SHOP SLOTS
    // =========================================

    private void CreateShopSlots()
    {
        if (shopItemsContainer == null || shopItemPrefab == null)
        {
            Debug.LogError(
                "Chưa gán ShopItemsContainer hoặc ShopItemPrefab!",
                this
            );

            return;
        }

        if (shopSlots.Count > 0)
            return;

        for (int i = 0; i < shopSlotCount; i++)
        {
            ShopItemUI slot = Instantiate(
                shopItemPrefab,
                shopItemsContainer
            );

            shopSlots.Add(slot);
            slotItems.Add(null);
            lockedSlots.Add(false);
        }
    }

    // =========================================
    // REFRESH SHOP
    // =========================================

    public void RefreshShop()
    {
        if (shopSlots.Count == 0)
            CreateShopSlots();

        for (int i = 0; i < shopSlots.Count; i++)
        {
            // Giữ nguyên Item nếu Slot đang bị khóa
            if (lockedSlots[i] && slotItems[i] != null)
                continue;

            ItemData newItem = GetRandomItem();

            slotItems[i] = newItem;
            lockedSlots[i] = false;

            InitializeShopSlot(i);
        }
    }

    // =========================================
    // GET RANDOM ITEM FROM DATABASE
    // =========================================

    private ItemData GetRandomItem()
    {
        if (itemDatabase == null)
        {
            Debug.LogWarning(
                "Chưa gán ItemDatabase!",
                this
            );

            return null;
        }

        List<ItemData> validItems =
            new List<ItemData>();

        foreach (ItemData item in itemDatabase.AllItems)
        {
            if (item != null)
                validItems.Add(item);
        }

        if (validItems.Count == 0)
        {
            Debug.LogWarning(
                "ItemDatabase không có Item hợp lệ!",
                this
            );

            return null;
        }

        int randomIndex =
            Random.Range(0, validItems.Count);

        return validItems[randomIndex];
    }

    // =========================================
    // INITIALIZE SHOP SLOT
    // =========================================

    private void InitializeShopSlot(int index)
    {
        ItemData item = slotItems[index];

        if (item == null)
        {
            shopSlots[index].SetInteractable(false);
            return;
        }

        shopSlots[index].Initialize(
            item,
            lockedSlots[index],

            (selectedItem) => BuyItem(index, selectedItem),

            (isLocked) => SetSlotLocked(index, isLocked)
        );

        shopSlots[index].SetInteractable(true);
    }

    // =========================================
    // LOCK / UNLOCK SLOT
    // =========================================

    private void SetSlotLocked(int index, bool isLocked)
    {
        if (index < 0 || index >= lockedSlots.Count)
            return;

        lockedSlots[index] = isLocked;

        Debug.Log(
            $"Shop Slot {index + 1}: " +
            $"{(isLocked ? "LOCKED" : "UNLOCKED")}"
        );
    }

    // =========================================
    // BUY ITEM
    // =========================================

    private void BuyItem(int index, ItemData item)
    {
        if (item == null ||
            resourceStorage == null ||
            itemInventory == null)
            return;

        if (index < 0 || index >= slotItems.Count)
            return;

        if (slotItems[index] != item)
            return;

        int price = item.BuyPrice;

        // Kiểm tra và trừ Gold
        if (!resourceStorage.SpendGold(price))
        {
            Debug.Log("Không đủ Gold để mua Item!");
            return;
        }

        // Thêm Item vào Inventory
        bool addedSuccessfully =
            itemInventory.AddItem(item);

        if (!addedSuccessfully)
        {
            resourceStorage.AddGold(price);

            Debug.LogWarning(
                "Mua Item thất bại, Gold đã được hoàn lại!"
            );

            return;
        }

        Debug.Log(
            $"Đã mua {item.ItemName} với giá {price} Gold."
        );

        // Mua xong thì mở khóa và thay Item mới
        lockedSlots[index] = false;
        slotItems[index] = GetRandomItem();

        InitializeShopSlot(index);

        RefreshOwnedItems();
        UpdateGoldDisplay();
    }

    // =========================================
    // ROLL SHOP
    // =========================================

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
        {
            Debug.Log("Tất cả Item đều đã bị khóa!");
            return;
        }

        // Trừ Gold theo giá Roll của Wave hiện tại
        if (!resourceStorage.SpendGold(currentRollCost))
        {
            Debug.Log("Không đủ Gold để Roll!");
            return;
        }

        // Chỉ thay đổi những Slot chưa khóa
        RefreshShop();

        UpdateGoldDisplay();

        Debug.Log(
            $"Đã Roll Shop! Tốn {currentRollCost} Gold."
        );
    }

    // =========================================
    // GOLD DISPLAY
    // =========================================

    private void UpdateGoldDisplay()
    {
        if (resourceStorage == null || goldText == null)
            return;

        goldText.text = resourceStorage.CurrentGold.ToString();

        lastDisplayedGold = resourceStorage.CurrentGold;
    }

    // =========================================
    // ROLL BUTTON TEXT
    // =========================================

    private void UpdateRollButtonText()
    {
        if (rollText == null)
            return;

        rollText.text =
            $"ROLL - {currentRollCost} GOLD";
    }

    // =========================================
    // OWNED ITEMS DISPLAY
    // =========================================

    private void RefreshOwnedItems()
    {
        if (itemInventory == null ||
            ownedItemsContainer == null ||
            ownedItemPrefab == null)
            return;

        // Xóa UI cũ
        foreach (Transform child in ownedItemsContainer)
        {
            Destroy(child.gameObject);
        }

        // Đếm số lượng từng loại Item
        Dictionary<ItemData, int> itemCounts =
            new Dictionary<ItemData, int>();

        foreach (OwnedItemInstance ownedItem in itemInventory.OwnedItems)
        {
            if (ownedItem == null ||
                ownedItem.ItemData == null)
                continue;

            ItemData item = ownedItem.ItemData;

            if (itemCounts.ContainsKey(item))
                itemCounts[item]++;
            else
                itemCounts.Add(item, 1);
        }

        // Tạo một UI cho mỗi loại Item
        foreach (KeyValuePair<ItemData, int> entry in itemCounts)
        {
            OwnedItemUI ownedSlot = Instantiate(
                ownedItemPrefab,
                ownedItemsContainer
            );

            ownedSlot.Initialize(
                entry.Key,
                entry.Value
            );
        }
    }
}
