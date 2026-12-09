using System.Collections.Generic;
using UnityEngine;

public class ItemDebugTester : MonoBehaviour
{
    [Header("Phím tắt Test")]
    [SerializeField] private KeyCode addItemKey = KeyCode.F1;

    [Header("Danh sách Item muốn test")]
    [Tooltip("Kéo các ScriptableObject ItemData cần test vào đây")]
    [SerializeField] private List<ItemData> testItems = new List<ItemData>();

    [Header("Chế độ thêm")]
    [Tooltip("Bật = Bấm F1 thêm toàn bộ danh sách cùng lúc. Tắt = Bấm F1 thêm lần lượt từng món theo thứ tự.")]
    [SerializeField] private bool addAllAtOnce = false;

    [Header("References (Tự tìm nếu để trống)")]
    [SerializeField] private PlayerItemInventory targetInventory;
    [SerializeField] private BrotatoStatsPanelUI statsPanelUI;

    private int currentIndex = 0;

    private void Update()
    {
        if (Input.GetKeyDown(addItemKey))
        {
            TriggerAddTestItem();
        }
    }

    public void TriggerAddTestItem()
    {
        if (testItems == null || testItems.Count == 0)
        {
            Debug.LogWarning("[ItemDebugTester] Chưa gán ItemData nào vào danh sách Test Items!", this);
            return;
        }

        if (targetInventory == null)
        {
            targetInventory = FindAnyObjectByType<PlayerItemInventory>();
            if (targetInventory == null)
            {
                Debug.LogError("[ItemDebugTester] Không tìm thấy PlayerItemInventory trên Scene!", this);
                return;
            }
        }

        if (addAllAtOnce)
        {
            foreach (ItemData item in testItems)
            {
                AddSingleItem(item);
            }
        }
        else
        {
            ItemData itemToAdd = testItems[currentIndex % testItems.Count];
            currentIndex++;
            AddSingleItem(itemToAdd);
        }

        // Ép cập nhật lại StatsPanel ngay lập tức
        if (statsPanelUI == null)
        {
            statsPanelUI = FindAnyObjectByType<BrotatoStatsPanelUI>();
        }

        if (statsPanelUI != null)
        {
            statsPanelUI.RefreshStats();
        }
    }

    private void AddSingleItem(ItemData item)
    {
        if (item == null)
        {
            Debug.LogWarning("[ItemDebugTester] Có phần tử null trong Test Items!", this);
            return;
        }

        targetInventory.AddItem(item);

        // Đồng bộ lại MaxHP nếu item có tăng/giảm máu tối đa
        CharacterStats stats = targetInventory.GetComponent<CharacterStats>();
        CharacterHealth health = targetInventory.GetComponent<CharacterHealth>();
        if (stats != null && health != null)
        {
            health.SetMaxHP(stats.MaxHP);
        }

        Debug.Log($"[ItemDebugTester] Đã thêm Item: {item.name}", this);
    }
}