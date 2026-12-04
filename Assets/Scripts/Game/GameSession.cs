using UnityEngine;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    [Header("Available Characters")]
    [SerializeField] private CharacterData[] availableCharacters;

    private const string SAVED_CHARACTER_KEY = "SavedCharacter";

    public CharacterData SelectedCharacter { get; private set; }

    // Đảm bảo Instance được reset khi bắt đầu Play Mode mới.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInstance()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        LoadSelectedCharacter();
    }

    public void SetSelectedCharacter(CharacterData character)
    {
        if (character == null)
        {
            Debug.LogError("CharacterData is null!");
            return;
        }

        SelectedCharacter = character;

        // Lưu tên nhân vật để khôi phục sau khi khởi động lại game.
        PlayerPrefs.SetString(
            SAVED_CHARACTER_KEY,
            character.characterName
        );

        PlayerPrefs.Save();

        Debug.Log("Saved character: " + character.characterName);
    }

    private void LoadSelectedCharacter()
    {
        if (!PlayerPrefs.HasKey(SAVED_CHARACTER_KEY))
        {
            Debug.Log("Chưa có nhân vật được lưu.");
            return;
        }

        string savedCharacterName =
            PlayerPrefs.GetString(SAVED_CHARACTER_KEY);

        if (availableCharacters == null)
        {
            Debug.LogError("Available Characters chưa được thiết lập!");
            return;
        }

        foreach (CharacterData character in availableCharacters)
        {
            if (character == null)
                continue;

            if (character.characterName == savedCharacterName)
            {
                SelectedCharacter = character;

                Debug.Log(
                    "Restored character: " + character.characterName
                );

                return;
            }
        }

        Debug.LogError(
            "Không tìm thấy nhân vật đã lưu: " + savedCharacterName
        );
    }

    public void ClearSelectedCharacter()
    {
        SelectedCharacter = null;

        PlayerPrefs.DeleteKey(SAVED_CHARACTER_KEY);
        PlayerPrefs.Save();

        Debug.Log("Đã xóa nhân vật được lưu.");
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}