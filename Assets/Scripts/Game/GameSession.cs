
using UnityEngine;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    public CharacterData SelectedCharacter { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetSelectedCharacter(CharacterData character)
    {
        if (character == null)
        {
            Debug.LogError("CharacterData is null!");
            return;
        }

        SelectedCharacter = character;

        Debug.Log("Saved character: " + character.characterName);
    }
}
