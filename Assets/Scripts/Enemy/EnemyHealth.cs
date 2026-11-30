using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    private float maxHP;
    private float currentHP;

    public void Initialize(EnemyData data)
    {
        if (data == null)
        {
            Debug.LogError("EnemyData is null!");
            return;
        }

        maxHP = data.maxHP;
        currentHP = maxHP;

    }

    public void TakeDamage(float damage)
    {
        currentHP -= damage;

        currentHP = Mathf.Max(currentHP, 0);

        Debug.Log("Enemy HP: " + currentHP + " / " + maxHP);

        if (currentHP <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}