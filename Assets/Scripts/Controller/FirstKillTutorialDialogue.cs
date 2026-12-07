using TMPro;
using UnityEngine;

public class FirstKillTutorialDialogue : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Kéo DarkBackGround (khung chứa chữ bên trong TutorialDialogue) vào đây")]
    [SerializeField] private GameObject dialogueContentPanel;

    [Tooltip("Kéo TutorialText vào đây")]
    [SerializeField] private TMP_Text dialogueText;

    [Header("First Kill Tutorial Content")]
    [TextArea(2, 5)]
    [SerializeField]
    private string firstKillMessage =
        "Quái vừa rơi ra EXP và Vàng! Lại gần để nhặt EXP thăng cấp và dùng Vàng mua đồ. (Nhấn Space để tiếp tục)";

    [SerializeField] private KeyCode dismissKey = KeyCode.Space;

    private bool hasTriggered = false;
    private bool isWaitingForSpace = false;

    private EnemyHealth trackedEnemy;

    private void Update()
    {
        if (isWaitingForSpace)
        {
            if (Input.GetKeyDown(dismissKey))
            {
                CloseTutorialAndResume();
            }
            return;
        }

        if (!hasTriggered)
        {
            if (trackedEnemy == null)
            {
                trackedEnemy = FindFirstObjectByType<EnemyHealth>();
                if (trackedEnemy != null)
                {
                    trackedEnemy.Died -= HandleFirstEnemyDied;
                    trackedEnemy.Died += HandleFirstEnemyDied;
                }
            }
            else if (trackedEnemy.IsDead)
            {
                HandleFirstEnemyDied(trackedEnemy);
            }
        }
    }

    private void OnDestroy()
    {
        if (trackedEnemy != null)
        {
            trackedEnemy.Died -= HandleFirstEnemyDied;
        }
    }

    private void HandleFirstEnemyDied(EnemyHealth deadEnemy)
    {
        if (hasTriggered)
            return;

        hasTriggered = true;

        if (trackedEnemy != null)
        {
            trackedEnemy.Died -= HandleFirstEnemyDied;
        }

        ShowTutorialAndPause();
    }

    private void ShowTutorialAndPause()
    {
        if (dialogueText != null)
        {
            dialogueText.text = firstKillMessage;
        }

        if (dialogueContentPanel != null)
        {
            dialogueContentPanel.SetActive(true);
            transform.SetAsLastSibling();
        }

        isWaitingForSpace = true;
        Time.timeScale = 0f;
    }

    private void CloseTutorialAndResume()
    {
        isWaitingForSpace = false;

        if (dialogueContentPanel != null)
        {
            dialogueContentPanel.SetActive(false);
        }

        Time.timeScale = 1f;
    }
}