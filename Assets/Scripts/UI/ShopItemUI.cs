using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemUI : MonoBehaviour
{
    [Header("Item Display")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text itemDescriptionText;

    [Header("Price Button")]
    [SerializeField] private Button priceButton;
    [SerializeField] private TMP_Text priceText;

    [Header("Lock Button")]
    [SerializeField] private Button lockButton;
    [SerializeField] private Image lockIcon;
    [SerializeField] private TMP_Text lockText;

    [Header("Lock Sprites (Optional)")]
    [SerializeField] private Sprite lockedSprite;
    [SerializeField] private Sprite unlockedSprite;

    private ItemData currentItem;
    private int displayPrice;
    private bool isLocked;

    private Action<ItemData> onBuyClicked;
    private Action<bool> onLockChanged;

    public ItemData CurrentItem => currentItem;
    public bool IsLocked => isLocked;

    private void Awake()
    {
        if (priceButton != null)
            priceButton.onClick.AddListener(HandlePriceClicked);

        if (lockButton != null)
            lockButton.onClick.AddListener(HandleLockClicked);
    }

    private void OnDestroy()
    {
        if (priceButton != null)
            priceButton.onClick.RemoveListener(HandlePriceClicked);

        if (lockButton != null)
            lockButton.onClick.RemoveListener(HandleLockClicked);
    }

    public void Initialize(
        ItemData item,
        bool locked,
        Action<ItemData> buyCallback,
        Action<bool> lockCallback,
        int? customPrice = null)
    {
        currentItem = item;
        displayPrice = customPrice ?? (item != null ? item.BuyPrice : 0);
        isLocked = locked;

        onBuyClicked = buyCallback;
        onLockChanged = lockCallback;

        UpdateDisplay();
        UpdateLockDisplay();
    }

    private void UpdateDisplay()
    {
        if (currentItem == null)
            return;

        if (itemIcon != null)
        {
            itemIcon.sprite = currentItem.Icon;
            itemIcon.enabled = currentItem.Icon != null;
        }

        if (itemNameText != null)
            itemNameText.text = currentItem.ItemName;

        if (itemDescriptionText != null)
            itemDescriptionText.text =
                currentItem.GetFormattedDescription();

        if (priceText != null)
            priceText.text = $"{displayPrice} Gold";
    }

    private void HandlePriceClicked()
    {
        if (currentItem == null)
            return;

        onBuyClicked?.Invoke(currentItem);
    }

    private void HandleLockClicked()
    {
        if (currentItem == null)
            return;

        isLocked = !isLocked;

        UpdateLockDisplay();

        onLockChanged?.Invoke(isLocked);
    }

    private void UpdateLockDisplay()
    {
        if (lockText != null)
            lockText.text = isLocked ? "LOCKED" : "LOCK";

        if (lockIcon != null)
        {
            Sprite targetSprite =
                isLocked ? lockedSprite : unlockedSprite;

            if (targetSprite != null)
                lockIcon.sprite = targetSprite;
        }
    }

    public void SetLocked(bool locked)
    {
        isLocked = locked;
        UpdateLockDisplay();
    }

    public void SetInteractable(bool interactable)
    {
        if (priceButton != null)
            priceButton.interactable = interactable;

        if (lockButton != null)
            lockButton.interactable = interactable;
    }
}