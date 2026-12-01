
using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float fallbackMaxHP = 50f;

    public SpriteRenderer spriteRenderer;

    private float maxHP;
    private float currentHP;
    private bool isInitialized = false;

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    public void Initialize(EnemyData data)
    {
        if (data == null)
        {
            Debug.LogError("EnemyData is null!", this);
            return;
        }

        maxHP = data.maxHP;
        currentHP = maxHP;
        isInitialized = true;
    }

    private void EnsureInitialized()
    {
        if (isInitialized) return;

        maxHP = Mathf.Max(1f, fallbackMaxHP);
        currentHP = maxHP;
        isInitialized = true;
    }

    public void TakeDamage(float damage)
    {
        EnsureInitialized();

        currentHP -= damage;
        currentHP = Mathf.Max(currentHP, 0f);

        if (spriteRenderer != null)
        {
            StartCoroutine(BlinkRed());
        }

        Debug.Log("Enemy HP: " + currentHP + " / " + maxHP, this);

        if (currentHP <= 0f)
        {
            Die();
        }
    }

    private IEnumerator BlinkRed()
    {
        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.1f);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.white;
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}
