using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class EnemyHealth : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    private float maxHP;
    private float currentHP;

    private bool isInitialized;
    private bool isDead;

    public float CurrentHP => currentHP;
    public float MaxHP => maxHP;
    public bool IsDead => isDead;

    public event Action<EnemyHealth> Died;

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    public void Initialize(EnemyData data, float hpMultiplier = 1f)
    {
        if (data == null)
        {
            Debug.LogError("EnemyData chưa được gán!", this);
            return;
        }

        float safeMultiplier = Mathf.Max(0.1f, hpMultiplier);
        maxHP = Mathf.Max(1f, data.maxHP * safeMultiplier);
        currentHP = maxHP;

        isInitialized = true;
        isDead = false;

        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = data.enemySprite;
            spriteRenderer.color = Color.white;
        }
    }

    public void TakeDamage(float damage)
    {
        if (!isInitialized || isDead || damage <= 0f)
            return;

        currentHP -= damage;
        currentHP = Mathf.Max(0f, currentHP);

        Debug.Log("Enemy HP: " + currentHP + " / " + maxHP, this);

        StartCoroutine(BlinkRed());

        if (currentHP <= 0f)
        {
            Die();
        }
    }

    public IEnumerator BlinkRed()
    {
        if (spriteRenderer == null) yield break;

        spriteRenderer.color = Color.silver;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;
    }

    public void Heal(float amount)
    {
        if (!isInitialized || isDead || amount <= 0f)
            return;

        currentHP += amount;
        currentHP = Mathf.Min(currentHP, maxHP);

        Debug.Log("Enemy được hồi máu: " + currentHP + " / " + maxHP, this);
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;
        Died?.Invoke(this);

        Destroy(gameObject);
    }
}