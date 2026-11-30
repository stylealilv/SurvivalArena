using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerHP : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public float playerHP = 100f;
    public TextMeshPro PlayerHpText;
    private bool isInvulnerable = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdatePlayerHpText();
    }

    public void TakeDamage(float damage)
    {
        if (isInvulnerable) return;

        playerHP -= damage;
        UpdatePlayerHpText();
        StartCoroutine(Invunerable());
    }

    private IEnumerator Invunerable()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(0.5f);
        isInvulnerable = false;
    }

    public void UpdatePlayerHpText()
    {
        if (PlayerHpText != null)
        {
            PlayerHpText.text = playerHP.ToString();
        }
    }
}