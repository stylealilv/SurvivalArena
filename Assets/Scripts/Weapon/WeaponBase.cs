
using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    [Header("Fallback Stats (khi chưa gọi Initialize)")]
    [SerializeField] private float fallbackDamage = 10f;
    [SerializeField] private float fallbackCooldown = 1f;
    [SerializeField] private float fallbackRange = 8f;

    protected WeaponInstance weaponInstance;

    protected float Damage => weaponInstance != null ? weaponInstance.Damage : fallbackDamage;
    protected float AttackCooldown => weaponInstance != null ? weaponInstance.AttackCooldown : fallbackCooldown;
    protected float AttackRange => weaponInstance != null ? weaponInstance.AttackRange : fallbackRange;

    private float attackTimer;

    public void Initialize(WeaponInstance instance)
    {
        if (instance == null || instance.weaponData == null)
        {
            Debug.LogError("WeaponInstance không hợp lệ!", this);
            return;
        }

        weaponInstance = instance;
        attackTimer = 0f;
    }

    protected virtual void Update()
    {
        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            Attack();
            attackTimer = AttackCooldown;
        }
    }

    protected abstract void Attack();
}
