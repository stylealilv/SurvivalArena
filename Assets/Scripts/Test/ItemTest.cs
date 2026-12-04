
using UnityEngine;

public class ItemTest : MonoBehaviour
{
    [SerializeField] private ItemData testItem;

    private PlayerItemInventory inventory;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            FindPlayerInventory();

            if (inventory == null)
            {
                Debug.LogError("Không tìm thấy PlayerItemInventory!");
                return;
            }

            if (testItem == null)
            {
                Debug.LogError("Chưa gán Test Item!");
                return;
            }

            inventory.AddItem(testItem);
        }
    }

    private void FindPlayerInventory()
    {
        CharacterStats playerStats =
            FindFirstObjectByType<CharacterStats>();

        if (playerStats == null)
        {
            Debug.LogError("Không tìm thấy Player CharacterStats!");
            return;
        }

        inventory =
            playerStats.GetComponent<PlayerItemInventory>();

        if (inventory == null)
        {
            Debug.LogError(
                "Player được tìm thấy nhưng không có PlayerItemInventory!",
                playerStats
            );
        }
    }
}
