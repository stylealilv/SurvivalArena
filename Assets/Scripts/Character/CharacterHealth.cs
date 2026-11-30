using System.Collections;
using TMPro;
using UnityEngine;

public class CharacterHealth : MonoBehaviour
{
    public float currentHp;
    private float maxHP;

    private TextMeshPro hpText;

    private bool isInvulnerable = false;

    private void Awake()
    {
        // Connect với UI
        hpText = GetComponentInChildren<TextMeshPro>();
    }

    public void SetMaxHP(float newMaxHP)
    {
        maxHP = newMaxHP;
        currentHp = maxHP;

        UpdatePlayerHpText();
    }

    public void TakeDamage(float damage)
    {
        if (isInvulnerable) return;

        currentHp -= damage;
        currentHp = Mathf.Max(currentHp, 0);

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
        if (hpText != null)
        {
            hpText.text = currentHp + " / " + maxHP;
        }
    }
}