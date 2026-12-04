using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class CharacterSelectionManager : MonoBehaviour
{
    [Header("Character Data")]
    [SerializeField] private CharacterData[] characters;

    [Header("Character Buttons")]
    [SerializeField] private Button[] characterButtons;

    [Header("Character Information UI")]
    [SerializeField] private Image characterIcon;
    [SerializeField] private TMP_Text characterName;
    [SerializeField] private TMP_Text characterDescription;

    [Header("Button Colors")]
    [SerializeField] private Color selectedColor = Color.green;
    [SerializeField] private Color normalColor = Color.white;

    private CharacterData selectedCharacter;

    private void Start()
    {
        for (int i = 0; i < characterButtons.Length; i++)
        {
            int index = i;

            characterButtons[i].onClick.AddListener(
                () => SelectCharacter(index)
            );
        }

        SelectCharacter(0);
    }

    public void SelectCharacter(int index)
    {
        if (characters == null ||
            index < 0 ||
            index >= characters.Length)
        {
            return;
        }

        selectedCharacter = characters[index];

        if (selectedCharacter == null)
        {
            Debug.LogError("CharacterData tại vị trí này đang bị null!");
            return;
        }

        characterName.text = selectedCharacter.characterName;
        characterDescription.text = selectedCharacter.description;
        characterIcon.sprite = selectedCharacter.characterIcon;

        UpdateButtonColors(index);
    }

    private void UpdateButtonColors(int selectedIndex)
    {
        for (int i = 0; i < characterButtons.Length; i++)
        {
            if (characterButtons[i] == null)
                continue;

            characterButtons[i].image.color =
                i == selectedIndex ? selectedColor : normalColor;
        }
    }

    public void ConfirmSelection()
    {
        if (selectedCharacter == null)
        {
            Debug.LogWarning("You haven't selected a character!");
            return;
        }

        if (GameSession.Instance == null)
        {
            Debug.LogError("GameSession not found!");
            return;
        }

        GameSession.Instance.SetSelectedCharacter(selectedCharacter);

        SceneManager.LoadScene("GamePlay");
    }
}