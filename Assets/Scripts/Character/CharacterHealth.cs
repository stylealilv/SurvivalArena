
using System;
using System.Collections;
using UnityEngine;

public class CharacterHealth : MonoBehaviour
{
    public float currentHp;

    private float maxHP;
    private bool isInvulnerable = false;

    // Survival Stats
    private float hpRegeneration;
    private float armor;
    private float dodgeChance;

    // Timer hồi máu
    private float regenerationTimer;
    private const float RegenerationInterval = 0.1f;

    public float MaxHP => maxHP;
    public float CurrentHP => currentHp;

    public event Action<float, float> OnHealthChanged;

    // Khởi tạo Max HP lần đầu
    public void SetMaxHP(float newMaxHP)
    {
        maxHP = Mathf.Max(1f, newMaxHP);
        currentHp = maxHP;

        NotifyHealthChanged();
    }

    // Cập nhật Max HP khi chỉ số thay đổi
    public void UpdateMaxHP(float newMaxHP)
    {
        maxHP = Mathf.Max(1f, newMaxHP);

        currentHp = Mathf.Min(currentHp, maxHP);

        NotifyHealthChanged();
    }

    // Nhận Survival Stats từ CharacterStats
    public void UpdateSurvivalStats(
        float newHPRegeneration,
        float newArmor,
        float newDodgeChance
    )
    {
        hpRegeneration = Mathf.Max(0f, newHPRegeneration);
        armor = Mathf.Max(0f, newArmor);
        dodgeChance = Mathf.Clamp01(newDodgeChance);
    }

    private void Update()
    {
        HandleHPRegeneration();
    }

    // Hồi máu theo thời gian
    private void HandleHPRegeneration()
    {
        if (hpRegeneration <= 0f)
            return;

        if (currentHp <= 0f || currentHp >= maxHP)
        {
            regenerationTimer = 0f;
            return;
        }

        regenerationTimer += Time.deltaTime;

        if (regenerationTimer < RegenerationInterval)
            return;

        float elapsedTime = regenerationTimer;
        regenerationTimer = 0f;

        float healAmount = hpRegeneration * elapsedTime;

        float previousHP = currentHp;

        currentHp = Mathf.Min(
            currentHp + healAmount,
            maxHP
        );

        if (!Mathf.Approximately(previousHP, currentHp))
        {
            NotifyHealthChanged();
        }
    }

    public void TakeDamage(float damage)
    {
        if (isInvulnerable)
            return;

        if (damage <= 0f)
            return;

        // Bước 1: Kiểm tra Dodge
        if (TryDodge())
        {
            Debug.Log("Player đã né được đòn tấn công!");

            return;
        }

        // Bước 2: Tính sát thương sau Armor
        float damageReceived = CalculateDamageAfterArmor(damage);

        if (damageReceived <= 0f)
            return;

        // Bước 3: Trừ HP
        currentHp -= damageReceived;
        currentHp = Mathf.Max(currentHp, 0f);

        NotifyHealthChanged();

        // Bước 4: Bắt đầu bất tử tạm thời
        StartCoroutine(Invulnerable());
    }

    // Kiểm tra xác suất né
    private bool TryDodge()
    {
        if (dodgeChance >= 1f)
            return true;

        if (dodgeChance <= 0f)
            return false;

        return UnityEngine.Random.value < dodgeChance;
    }

    // Tính sát thương sau Armor
    private float CalculateDamageAfterArmor(float incomingDamage)
    {
        float damageReduction = 1f + (0.06f * armor);

        return incomingDamage / damageReduction;
    }

    // Bất tử tạm thời sau khi nhận sát thương
    private IEnumerator Invulnerable()
    {
        isInvulnerable = true;

        yield return new WaitForSeconds(0.2f);

        isInvulnerable = false;
    }

    private void NotifyHealthChanged()
    {
        OnHealthChanged?.Invoke(currentHp, maxHP);
    }
}
