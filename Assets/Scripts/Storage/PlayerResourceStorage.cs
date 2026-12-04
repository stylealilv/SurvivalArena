
using System;
using UnityEngine;

public class PlayerResourceStorage : MonoBehaviour
{
    [Header("Current Resources")]
    [SerializeField] private int currentExperience;
    [SerializeField] private int currentGold;

    [Header("Stored Crates")]
    [Min(0)]
    [SerializeField] private int currentCrates;

    public int CurrentExperience => currentExperience;
    public int CurrentGold => currentGold;
    public int CurrentCrates => currentCrates;

    // Thông báo khi EXP thay đổi
    public event Action<int> OnExperienceChanged;

    // Thông báo khi Gold thay đổi
    public event Action<int> OnGoldChanged;

    // Thông báo khi số lượng Crate thay đổi
    public event Action<int> OnCrateChanged;

    // =========================================
    // EXPERIENCE
    // =========================================

    public void AddExperience(int amount)
    {
        if (amount <= 0)
            return;

        currentExperience += amount;

        Debug.Log(
            $"Đã nhận {amount} EXP. EXP hiện tại: {currentExperience}",
            this
        );

        OnExperienceChanged?.Invoke(currentExperience);
    }

    // Tiêu thụ EXP khi lên Level
    public bool SpendExperience(int amount)
    {
        if (amount <= 0)
            return false;

        if (currentExperience < amount)
            return false;

        currentExperience -= amount;

        Debug.Log(
            $"Đã sử dụng {amount} EXP. EXP còn lại: {currentExperience}",
            this
        );

        OnExperienceChanged?.Invoke(currentExperience);

        return true;
    }

    // =========================================
    // GOLD
    // =========================================

    public void AddGold(int amount)
    {
        if (amount <= 0)
            return;

        currentGold += amount;

        Debug.Log(
            $"Đã nhận {amount} Gold. Tổng Gold: {currentGold}",
            this
        );

        OnGoldChanged?.Invoke(currentGold);
    }

    // Tiêu thụ Gold khi mua Item trong Shop
    public bool SpendGold(int amount)
    {
        if (amount <= 0)
            return false;

        if (currentGold < amount)
            return false;

        currentGold -= amount;

        Debug.Log(
            $"Đã sử dụng {amount} Gold. Gold còn lại: {currentGold}",
            this
        );

        OnGoldChanged?.Invoke(currentGold);

        return true;
    }

    // =========================================
    // CRATE
    // =========================================

    public void AddCrate()
    {
        currentCrates++;

        Debug.Log(
    $"[CRATE DEBUG] ADD | " +
    $"Object: {gameObject.name} | " +
    $"Crates: {currentCrates}",
    this
);

        OnCrateChanged?.Invoke(currentCrates);
    }

    // Tiêu thụ 1 Crate khi mở
    public bool SpendCrate()
    {
        if (currentCrates <= 0)
            return false;

        currentCrates--;

        Debug.Log(
            $"Đã sử dụng 1 Crate. Crate còn lại: {currentCrates}",
            this
        );

        OnCrateChanged?.Invoke(currentCrates);

        return true;
    }

    // =========================================
    // RESET RESOURCES
    // =========================================

    public void ResetResources()
    {
        currentExperience = 0;
        currentGold = 0;
        currentCrates = 0;

        OnExperienceChanged?.Invoke(currentExperience);
        OnGoldChanged?.Invoke(currentGold);
        OnCrateChanged?.Invoke(currentCrates);

        Debug.Log("Đã reset EXP, Gold và Crate!", this);
    }
}
