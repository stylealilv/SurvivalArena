
using System;
using UnityEngine;
using Unity.Cinemachine;

public class CharacterSpawner : MonoBehaviour
{
    [Header("Character Prefab")]
    [SerializeField] private GameObject characterPrefab;

    [Header("Spawn Position")]
    [SerializeField] private Transform spawnPoint;

    [Header("Camera")]
    [SerializeField] private CinemachineCamera cinemachineCamera;

    private Vector3 initialSpawnPosition;

    private GameObject spawnedCharacter;
    private CharacterMovement spawnedCharacterMovement;

    public CharacterMovement SpawnedCharacterMovement =>
        spawnedCharacterMovement;

    public event Action<CharacterMovement> OnCharacterSpawned;

    private void Start()
    {
        initialSpawnPosition = spawnPoint != null
            ? spawnPoint.position
            : Vector3.zero;

        SpawnCharacter();
    }

    private void SpawnCharacter()
    {
        if (GameSession.Instance == null)
        {
            Debug.LogError("Không tìm thấy GameSession!");
            return;
        }

        CharacterData selectedCharacter =
            GameSession.Instance.SelectedCharacter;

        if (selectedCharacter == null)
        {
            Debug.LogError("Chưa có CharacterData được chọn!");
            return;
        }

        if (characterPrefab == null)
        {
            Debug.LogError("Chưa gán CharacterPrefab!");
            return;
        }

        spawnedCharacter = Instantiate(
            characterPrefab,
            initialSpawnPosition,
            Quaternion.identity
        );

        CharacterStats stats =
            spawnedCharacter.GetComponent<CharacterStats>();

        if (stats == null)
        {
            Debug.LogError(
                "CharacterPrefab không có CharacterStats!"
            );

            Destroy(spawnedCharacter);
            spawnedCharacter = null;
            return;
        }

        stats.Initialize(selectedCharacter);

        spawnedCharacterMovement =
            spawnedCharacter.GetComponent<CharacterMovement>();

        if (spawnedCharacterMovement == null)
        {
            Debug.LogError(
                "CharacterPrefab không có CharacterMovement!"
            );

            Destroy(spawnedCharacter);
            spawnedCharacter = null;
            return;
        }

        SpriteRenderer sr =
            spawnedCharacter.GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            Debug.Log("Spawned Character Sprite: " + sr.sprite);
        }
        else
        {
            Debug.LogError("Character không có SpriteRenderer!");
        }

        if (cinemachineCamera != null)
        {
            cinemachineCamera.Target.TrackingTarget =
                spawnedCharacter.transform;
        }

        // Thông báo cho các hệ thống khác biết Player đã được Spawn
        OnCharacterSpawned?.Invoke(spawnedCharacterMovement);

        Debug.Log(
            "Spawned character: " +
            selectedCharacter.characterName
        );
    }

    public void ReturnCharacterToSpawnPosition()
    {
        if (spawnedCharacter == null)
        {
            Debug.LogWarning("Không tìm thấy Player để đưa về Spawn Point!");
            return;
        }

        // Đưa Player về vị trí ban đầu
        spawnedCharacter.transform.position = initialSpawnPosition;

        // Xóa vận tốc còn sót lại
        Rigidbody2D rb =
            spawnedCharacter.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        Debug.Log("Đã đưa Player về vị trí Spawn ban đầu!");
    }
}
