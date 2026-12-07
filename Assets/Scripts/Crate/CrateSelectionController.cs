using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class CrateSelectionController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaveEndProcessor waveEndProcessor;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private ItemRewardGenerator itemRewardGenerator;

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

    [Header("Fallback Item Pool (Dự phòng nếu chưa gán ItemRewardGenerator)")]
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
            waveEndProcessor = FindFirstObjectByType<WaveEndProcessor>();

        if (waveManager == null)
            waveManager = FindFirstObjectByType<WaveManager>();

        if (itemRewardGenerator == null)
            itemRewardGenerator = FindFirstObjectByType<ItemRewardGenerator>(FindObjectsInactive.Include);

        if (waveEndProcessor != null)
        {
            waveEndProcessor.OnCrateSelectionRequested -= HandleCrateSelectionRequested;
            waveEndProcessor.OnCrateSelectionRequested += HandleCrateSelectionRequested;
        }
        else
        {
            Debug.LogError("Không tìm thấy WaveEndProcessor!", this);
        }
    }

    private void OnDisable()
    {
        if (waveEndProcessor != null)
            waveEndProcessor.OnCrateSelectionRequested -= HandleCrateSelectionRequested;
    }

    private void OnDestroy()
    {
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
        PlayerItemInventory inv = FindFirstObjectByType<PlayerItemInventory>();
        if (inv != null)
        {
            itemInventory = inv;
            resourceStorage = inv.GetComponent<PlayerResourceStorage>();
            return;
        }

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            resourceStorage = playerObject.GetComponent<PlayerResourceStorage>();
            itemInventory = playerObject.GetComponent<PlayerItemInventory>();
        }
    }

    // =========================================
    // START CRATE SELECTION
    // =========================================

    private void HandleCrateSelectionRequested()
    {
        FindPlayerReferences();

        if (resourceStorage == null)
        {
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
        if (resourceStorage == null || resourceStorage.CurrentCrates <= 0)
        {
            FinishCrateSelection();
            return;
        }

        currentItem = GetRandomItem();

        if (currentItem == null)
        {
            Debug.LogError("Không có Item hợp lệ để mở Crate!", this);
            FinishCrateSelection();
            return;
        }

        if (!resourceStorage.SpendCrate())
        {
            FinishCrateSelection();
            return;
        }

        isWaitingForChoice = true;

        UpdateCrateUI();
        crateSelectionPanel.SetActive(true);
        SetButtonsInteractable(true);

        Debug.Log($"Mở Crate (Wave {GetCurrentWave()}): {currentItem.ItemName} [{currentItem.Tier}]", this);
    }

    private int GetCurrentWave()
    {
        if (waveManager == null)
            waveManager = FindFirstObjectByType<WaveManager>();

        return waveManager != null ? Mathf.Max(1, waveManager.CurrentWaveNumber) : 1;
    }

    private ItemData GetRandomItem()
    {
        if (itemRewardGenerator == null)
            itemRewardGenerator = FindFirstObjectByType<ItemRewardGenerator>(FindObjectsInactive.Include);

        if (itemRewardGenerator != null)
        {
            ItemData generated = itemRewardGenerator.GenerateRandomItem(GetCurrentWave());
            if (generated != null)
                return generated;
        }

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

        return validItems[Random.Range(0, validItems.Count)];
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
            crateCountText.text = "Crates remaining: " + resourceStorage.CurrentCrates;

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
            itemDescriptionText.text = currentItem.GetFormattedDescription();

        if (sellButtonText != null)
            sellButtonText.text = $"SELL {currentItem.SellPrice}";
    }

    // =========================================
    // TAKE & SELL
    // =========================================

    private void HandleTakeClicked()
    {
        if (!isWaitingForChoice || currentItem == null || itemInventory == null)
            return;

        SetButtonsInteractable(false);

        if (!itemInventory.AddItem(currentItem))
        {
            SetButtonsInteractable(true);
            return;
        }

        CompleteCurrentCrate();
    }

    private void HandleSellClicked()
    {
        if (!isWaitingForChoice || currentItem == null || resourceStorage == null)
            return;

        SetButtonsInteractable(false);

        resourceStorage.AddGold(currentItem.SellPrice);
        CompleteCurrentCrate();
    }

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

    private void FinishCrateSelection()
    {
        isWaitingForChoice = false;
        currentItem = null;

        if (crateSelectionPanel != null)
            crateSelectionPanel.SetActive(false);

        if (waveEndProcessor != null)
            waveEndProcessor.CompleteCrateSelection();
    }
}