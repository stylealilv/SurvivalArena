
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OwnedItemUI : MonoBehaviour
{
    [Header("Item Display")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemCountText;

    public void Initialize(ItemData item, int count)
    {
        if (item == null)
        {
            Debug.LogWarning("OwnedItemUI nhận ItemData null!", this);
            return;
        }

        if (itemIcon != null)
        {
            itemIcon.sprite = item.Icon;
            itemIcon.enabled = item.Icon != null;
        }

        if (itemCountText != null)
        {
            if (count >= 2)
            {
                itemCountText.gameObject.SetActive(true);
                itemCountText.text = $"x{count}";
            }
            else
            {
                itemCountText.gameObject.SetActive(false);
            }
        }
    }
}
