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

    private void Start()
    {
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

        Vector3 spawnPosition = spawnPoint != null
            ? spawnPoint.position
            : Vector3.zero;

        GameObject character = Instantiate(
            characterPrefab,
            spawnPosition,
            Quaternion.identity
        );

        CharacterStats stats =
            character.GetComponent<CharacterStats>();

        if (stats == null)
        {
            Debug.LogError(
                "CharacterPrefab không có CharacterStats!"
            );

            Destroy(character);
            return;
        }

        stats.Initialize(selectedCharacter);

        SpriteRenderer sr =
            character.GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            Debug.Log(
                "Spawned Character Sprite: " + sr.sprite
            );
        }
        else
        {
            Debug.LogError("Character không có SpriteRenderer!");
        }

        if (cinemachineCamera != null)
        {
            cinemachineCamera.Target.TrackingTarget =
                character.transform;
        }

        Debug.Log(
            "Spawned character: " +
            selectedCharacter.characterName
        );
    }
}