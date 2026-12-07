
using UnityEngine;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    [Header("Available Characters")]
    [SerializeField] private CharacterData[] availableCharacters;

    private const string SAVED_CHARACTER_KEY = "SavedCharacter";

    public CharacterData SelectedCharacter { get; private set; }

    // Chỉ dùng để xác định có cần hiện Tutorial khi vào Gameplay.
    private bool tutorialPending;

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

    // Đánh dấu có cần hiện Tutorial hay không.
    public void SetTutorialPending(bool value)
    {
        tutorialPending = value;
    }

    // Lấy trạng thái và tiêu thụ yêu cầu hiện Tutorial.
    public bool ConsumeTutorialPending()
    {
        bool result = tutorialPending;
        tutorialPending = false;

        return result;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
