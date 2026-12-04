
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourceCollectionController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaveEndProcessor waveEndProcessor;

    [Header("Collection Settings")]
    [SerializeField] private float attractionSpeed = 6f;

    [Header("After Collection")]
    [SerializeField] private float displayDuration = 1.5f;

    private PlayerResourceStorage playerStorage;

    private readonly HashSet<PickupItem> pendingPickups =
        new HashSet<PickupItem>();

    private Coroutine collectionCoroutine;

    private void Awake()
    {
        if (waveEndProcessor == null)
        {
            waveEndProcessor =
                FindFirstObjectByType<WaveEndProcessor>();
        }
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
            waveEndProcessor.OnResourceCollectionRequested +=
                HandleResourceCollectionRequested;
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
            waveEndProcessor.OnResourceCollectionRequested -=
                HandleResourceCollectionRequested;
        }

        if (collectionCoroutine != null)
        {
            StopCoroutine(collectionCoroutine);
            collectionCoroutine = null;
        }

        pendingPickups.Clear();
    }

    private void HandleResourceCollectionRequested()
    {
        if (collectionCoroutine != null)
            return;

        Debug.Log("Bắt đầu thu gom tài nguyên cuối Wave!", this);

        StartResourceCollection();
    }

    private void StartResourceCollection()
    {
        CharacterStats player =
            FindFirstObjectByType<CharacterStats>();

        if (player == null)
        {
            Debug.LogError(
                "Không tìm thấy Player có CharacterStats!",
                this
            );

            CompleteCollection();
            return;
        }

        playerStorage =
            player.GetComponent<PlayerResourceStorage>();

        if (playerStorage == null)
        {
            Debug.LogError(
                "Player không có PlayerResourceStorage!",
                player
            );

            CompleteCollection();
            return;
        }

        PickupItem[] pickups =
            FindObjectsByType<PickupItem>(
                FindObjectsSortMode.None
            );

        pendingPickups.Clear();

        foreach (PickupItem pickup in pickups)
        {
            if (pickup == null || pickup.IsCollected)
                continue;

            bool started = pickup.AttractTo(
                playerStorage,
                attractionSpeed
            );

            if (started)
            {
                pendingPickups.Add(pickup);
            }
        }

        Debug.Log(
            $"Tìm thấy {pendingPickups.Count} tài nguyên cần thu gom.",
            this
        );

        if (pendingPickups.Count == 0)
        {
            CompleteCollection();
            return;
        }

        collectionCoroutine =
            StartCoroutine(WaitForCollection());
    }

    private IEnumerator WaitForCollection()
    {
        // Chờ tất cả Pickup được thu gom.
        while (pendingPickups.Count > 0)
        {
            pendingPickups.RemoveWhere(
                pickup => pickup == null || pickup.IsCollected
            );

            yield return null;
        }

        Debug.Log(
            "Đã thu gom xong! Giữ Gameplay UI để người chơi xem tài nguyên.",
            this
        );

        // Giữ màn hình Gameplay thêm vài giây.
        yield return new WaitForSeconds(displayDuration);

        collectionCoroutine = null;

        CompleteCollection();
    }

    private void CompleteCollection()
    {
        pendingPickups.Clear();

        Debug.Log(
            "Hoàn tất thu gom tài nguyên và thời gian hiển thị!",
            this
        );

        if (waveEndProcessor != null)
        {
            waveEndProcessor.CompleteResourceCollection();
        }
    }
}
