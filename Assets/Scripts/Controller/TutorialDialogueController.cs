
using UnityEngine;
using TMPro;

public class TutorialDialogueController : MonoBehaviour
{
    [Header("Tutorial UI")]
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Dialogue Content")]
    [TextArea(5, 10)]
    [SerializeField]
    private string tutorialMessage =
        "HOW TO PLAY\n\n" +
        "MOVEMENT\n" +
        "Use WASD to move your character.\n\n" +
        "AUTO ATTACK\n" +
        "Your character automatically attacks nearby enemies.\n\n" +
        "PRESS SPACE TO START";

    private bool isTutorialOpen;

    private void Awake()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
    }

    private void Start()
    {
        if (GameSession.Instance == null)
        {
            Debug.LogError("Không tìm thấy GameSession!");
            return;
        }

        bool shouldShowTutorial =
            GameSession.Instance.ConsumeTutorialPending();

        if (shouldShowTutorial)
        {
            ShowTutorial();
        }
    }

    private void Update()
    {
        if (!isTutorialOpen)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            CloseTutorial();
        }
    }

    private void ShowTutorial()
    {
        if (tutorialPanel == null)
        {
            Debug.LogError("Chưa gán Tutorial Panel!");
            return;
        }

        if (dialogueText == null)
        {
            Debug.LogError("Chưa gán Dialogue Text!");
            return;
        }

        dialogueText.text = tutorialMessage;

        tutorialPanel.SetActive(true);

        isTutorialOpen = true;

        Time.timeScale = 0f;

        Debug.Log("Tutorial Dialogue đã mở.");
    }

    private void CloseTutorial()
    {
        tutorialPanel.SetActive(false);

        isTutorialOpen = false;

        Time.timeScale = 1f;

        Debug.Log("Tutorial Dialogue đã đóng. Bắt đầu Gameplay!");
    }
}
