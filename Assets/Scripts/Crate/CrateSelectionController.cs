
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class CrateSelectionController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaveEndProcessor waveEndProcessor;

    [Header("Player References")]
    [SerializeField] private PlayerResourceStorage resourceStorage;
    [SerializeField] private PlayerItemInventory itemInventory;

    [Header("Crate UI")]
    [SerializeField] private GameObject crateSelectionPanel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text crateCountText;

    [Header("Item Display")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text itemTierText;
    [SerializeField] private TMP_Text itemDescriptionText;

    [Header("Action Buttons")]
    [SerializeField] private Button takeButton;
    [SerializeField] private Button sellButton;
    [SerializeField] private TMP_Text sellButtonText;

    [Header("Item Pool")]
    [SerializeField] private ItemData[] availableItems;

    private ItemData currentItem;
    private bool isWaitingForChoice;

    private void Awake()
    {
        if (crateSelectionPanel != null)
            crateSelectionPanel.SetActive(false);

        if (takeButton != null)
            takeButton.onClick.AddListener(HandleTakeClicked);

        if (sellButton != null)
            sellButton.onClick.AddListener(HandleSellClicked);
    }

    private void OnEnable()
    {
        if (waveEndProcessor == null)
        {
            waveEndProcessor =
                FindFirstObjectByType<WaveEndProcessor>();
        }

        if (waveEndProcessor != null)
        {
            waveEndProcessor.OnCrateSelectionRequested +=
                HandleCrateSelectionRequested;
        }
        else
        {
            Debug.LogError(
                "Không tìm thấy WaveEndProcessor!",
                this
            );
        }
    }

    private void OnDisable()
    {
        if (waveEndProcessor != null)
        {
            waveEndProcessor.OnCrateSelectionRequested -=
                HandleCrateSelectionRequested;
        }

        if (takeButton != null)
            takeButton.onClick.RemoveListener(HandleTakeClicked);

        if (sellButton != null)
            sellButton.onClick.RemoveListener(HandleSellClicked);
    }

    // =========================================
    // FIND PLAYER
    // =========================================

    private void FindPlayerReferences()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
        {
            Debug.LogError(
                "Không tìm thấy GameObject có Tag Player!",
                this
            );
            return;
        }

        resourceStorage =
            playerObject.GetComponent<PlayerResourceStorage>();

        itemInventory =
            playerObject.GetComponent<PlayerItemInventory>();

        if (resourceStorage == null)
        {
            Debug.LogError(
                "Player không có PlayerResourceStorage!",
                playerObject
            );
        }

        if (itemInventory == null)
        {
            Debug.LogError(
                "Player không có PlayerItemInventory!",
                playerObject
            );
        }

        Debug.Log(
            $"[CRATE DEBUG] Player: {playerObject.name} | " +
            $"Crates: {resourceStorage?.CurrentCrates}",
            this
        );
    }

    // =========================================
    // START CRATE SELECTION
    // =========================================

    private void HandleCrateSelectionRequested()
    {
        Debug.Log("Bắt đầu Crate Selection!", this);

        FindPlayerReferences();

        if (resourceStorage == null)
        {
            FinishCrateSelection();
            return;
        }

        if (availableItems == null || availableItems.Length == 0)
        {
            Debug.LogError(
                "Danh sách Available Items đang trống!",
                this
            );

            FinishCrateSelection();
            return;
        }

        OpenNextCrate();
    }

    // =========================================
    // OPEN NEXT CRATE
    // =========================================

    private void OpenNextCrate()
    {
        if (resourceStorage == null)
        {
            FinishCrateSelection();
            return;
        }

        if (resourceStorage.CurrentCrates <= 0)
        {
            FinishCrateSelection();
            return;
        }

        // Chọn Item trước khi trừ Crate.
        currentItem = GetRandomItem();

        if (currentItem == null)
        {
            Debug.LogError(
                "Không có Item hợp lệ trong Available Items!",
                this
            );

            FinishCrateSelection();
            return;
        }

        // Chỉ trừ Crate sau khi tìm được Item.
        if (!resourceStorage.SpendCrate())
        {
            FinishCrateSelection();
            return;
        }

        isWaitingForChoice = true;

        UpdateCrateUI();

        crateSelectionPanel.SetActive(true);

        SetButtonsInteractable(true);

        Debug.Log(
            $"Đang mở Crate. Item nhận được: {currentItem.ItemName}",
            this
        );
    }

    private ItemData GetRandomItem()
    {
        if (availableItems == null || availableItems.Length == 0)
            return null;

        List<ItemData> validItems = new List<ItemData>();

        foreach (ItemData item in availableItems)
        {
            if (item != null)
                validItems.Add(item);
        }

        if (validItems.Count == 0)
            return null;

        int randomIndex = Random.Range(0, validItems.Count);

        return validItems[randomIndex];
    }

    // =========================================
    // UPDATE UI
    // =========================================

    private void UpdateCrateUI()
    {
        if (currentItem == null)
            return;

        if (titleText != null)
            titleText.text = "CRATE REWARD";

        if (crateCountText != null)
        {
            crateCountText.text =
                "Crates remaining: " +
                resourceStorage.CurrentCrates;
        }

        if (itemIcon != null)
        {
            itemIcon.sprite = currentItem.Icon;
            itemIcon.enabled = currentItem.Icon != null;
        }

        if (itemNameText != null)
            itemNameText.text = currentItem.ItemName;

        if (itemTierText != null)
            itemTierText.text = currentItem.Tier.ToString();

        if (itemDescriptionText != null)
        {
            itemDescriptionText.text =
                currentItem.GetFormattedDescription();
        }

        // Hiển thị giá bán trên nút Sell.
        if (sellButtonText != null)
        {
            sellButtonText.text =
                $"SELL {currentItem.SellPrice}";
        }
    }

    // =========================================
    // TAKE ITEM
    // =========================================

    private void HandleTakeClicked()
    {
        if (!isWaitingForChoice || currentItem == null)
            return;

        if (itemInventory == null)
        {
            Debug.LogError(
                "Player không có PlayerItemInventory!",
                this
            );
            return;
        }

        SetButtonsInteractable(false);

        bool success = itemInventory.AddItem(currentItem);

        if (!success)
        {
            Debug.LogError(
                "Không thể thêm Item vào Inventory!",
                this
            );

            SetButtonsInteractable(true);
            return;
        }

        Debug.Log(
            $"Đã nhận Item: {currentItem.ItemName}",
            this
        );

        CompleteCurrentCrate();
    }

    // =========================================
    // SELL ITEM
    // =========================================

    private void HandleSellClicked()
    {
        if (!isWaitingForChoice || currentItem == null)
            return;

        if (resourceStorage == null)
            return;

        SetButtonsInteractable(false);

        int sellPrice = currentItem.SellPrice;

        resourceStorage.AddGold(sellPrice);

        Debug.Log(
            $"Đã bán {currentItem.ItemName}, nhận {sellPrice} Gold.",
            this
        );

        CompleteCurrentCrate();
    }

    // =========================================
    // COMPLETE CURRENT CRATE
    // =========================================

    private void CompleteCurrentCrate()
    {
        isWaitingForChoice = false;
        currentItem = null;

        if (crateSelectionPanel != null)
            crateSelectionPanel.SetActive(false);

        OpenNextCrate();
    }

    private void SetButtonsInteractable(bool interactable)
    {
        if (takeButton != null)
            takeButton.interactable = interactable;

        if (sellButton != null)
            sellButton.interactable = interactable;
    }

    // =========================================
    // FINISH CRATE SELECTION
    // =========================================

    private void FinishCrateSelection()
    {
        isWaitingForChoice = false;
        currentItem = null;

        if (crateSelectionPanel != null)
            crateSelectionPanel.SetActive(false);

        Debug.Log(
            "Đã xử lý xong toàn bộ Crate!",
            this
        );

        if (waveEndProcessor != null)
        {
            waveEndProcessor.CompleteCrateSelection();
        }
    }
}
