
using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    protected WeaponInstance weaponInstance;

    protected float Damage => weaponInstance.Damage;
    protected float AttackCooldown => weaponInstance.AttackCooldown;
    protected float AttackRange => weaponInstance.AttackRange;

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

        Debug.Log(
            weaponInstance.weaponData.weaponName +
            " initialized at Level " + weaponInstance.level
        );
    }

    protected virtual void Update()
    {
        if (weaponInstance == null) return;

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            Attack();

            attackTimer = AttackCooldown;
        }
    }

    protected abstract void Attack();
}
