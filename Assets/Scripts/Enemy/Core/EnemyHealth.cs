using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class EnemyHealth : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Hit Feedback")]
    [SerializeField] private Color hitFlashColor = new Color(1f, 0.45f, 0.45f, 1f);
    [SerializeField] private float hitFlashDuration = 0.09f;
    [SerializeField] private float hitPunchScale = 1.12f;

    private float maxHP;
    private float currentHP;

    private bool isInitialized;
    private bool isDead;

    private Vector3 originalScale;
    private Coroutine hitFeedbackCoroutine;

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

        originalScale = transform.localScale;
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

        transform.localScale = originalScale;

        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = data.enemySprite;
            spriteRenderer.color = Color.white;
        }
    }

    // Giữ nguyên overload 1 tham số để tương thích 100% với các vũ khí hiện có
    public void TakeDamage(float damage)
    {
        TakeDamage(damage, false);
    }

    // Overload 2 tham số để hiển thị đúng màu & kích thước đòn chí mạng (Crit)
    public void TakeDamage(float damage, bool isCritical)
    {
        if (!isInitialized || isDead || damage <= 0f)
            return;

        currentHP -= damage;
        currentHP = Mathf.Max(0f, currentHP);

        // Hiện số sát thương bay lên trên đầu quái
        Vector3 popupPos = spriteRenderer != null
            ? new Vector3(spriteRenderer.bounds.center.x, spriteRenderer.bounds.max.y, 0f)
            : transform.position;

        DamagePopup.Create(popupPos, damage, isCritical);

        if (hitFeedbackCoroutine != null)
        {
            StopCoroutine(hitFeedbackCoroutine);
        }
        hitFeedbackCoroutine = StartCoroutine(PlayHitFeedback());

        if (currentHP <= 0f)
        {
            Die();
        }
    }

    private IEnumerator PlayHitFeedback()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = hitFlashColor;
        }

        transform.localScale = originalScale * hitPunchScale;

        yield return new WaitForSeconds(hitFlashDuration);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.white;
        }

        transform.localScale = originalScale;
        hitFeedbackCoroutine = null;
    }

    public void Heal(float amount)
    {
        if (!isInitialized || isDead || amount <= 0f)
            return;

        currentHP += amount;
        currentHP = Mathf.Min(currentHP, maxHP);
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;
        Died?.Invoke(this);

        Destroy(gameObject);
    }
}