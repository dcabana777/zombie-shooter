using System;
using UnityEngine;

public class PlayerProgression : MonoBehaviour
{
    [Header("XP")]
    [SerializeField] private int baseXPRequired = 100;
    [SerializeField] private float xpRequirementMultiplier = 1.25f;

    [Header("Level Up")]
    [SerializeField, Range(0f, 1f)] private float healPercentOnLevelUp = 0.20f;

    [Header("Weapon Unlocks (number of XP-bar fills)")]
    [SerializeField] private int shotgunUnlockAfterFills = 3;
    [SerializeField] private int sniperUnlockAfterFills = 6;

    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerShoot playerShoot;

    private int currentXP;
    private int totalXP;
    private int upgradeCount;
    private int pendingUpgradeChoices;
    private int xpRequired;

    public int CurrentXP => currentXP;
    public int TotalXP => totalXP;
    public int UpgradeCount => upgradeCount;
    public int DisplayLevel => upgradeCount + 1;
    public int PendingUpgradeChoices => pendingUpgradeChoices;
    public int XPRequired => xpRequired;

    public event Action<int, int, int, int> ProgressChanged;
    public event Action UpgradeAvailable;

    private void Awake()
    {
        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();

        if (playerShoot == null)
            playerShoot = GetComponent<PlayerShoot>();

        xpRequired = CalculateXPRequirement(upgradeCount);
    }

    private void Start()
    {
        ProgressChanged?.Invoke(currentXP, xpRequired, totalXP, DisplayLevel);
    }

    public void AddXP(int amount)
    {
        if (amount <= 0)
            return;

        currentXP += amount;
        totalXP += amount;

        bool gainedUpgrade = false;

        while (currentXP >= xpRequired)
        {
            currentXP -= xpRequired;
            upgradeCount++;
            pendingUpgradeChoices++;
            gainedUpgrade = true;

            playerHealth?.HealPercent(healPercentOnLevelUp);
            HandleWeaponUnlocks();
            xpRequired = CalculateXPRequirement(upgradeCount);
        }

        ProgressChanged?.Invoke(currentXP, xpRequired, totalXP, DisplayLevel);

        if (gainedUpgrade)
            UpgradeAvailable?.Invoke();
    }

    public void ConsumeUpgradeChoice()
    {
        if (pendingUpgradeChoices > 0)
            pendingUpgradeChoices--;
    }

    private void HandleWeaponUnlocks()
    {
        if (playerShoot == null)
            return;

        if (upgradeCount >= shotgunUnlockAfterFills)
            playerShoot.UnlockWeapon(1);

        if (upgradeCount >= sniperUnlockAfterFills)
            playerShoot.UnlockWeapon(2);
    }

    private int CalculateXPRequirement(int fillsCompleted)
    {
        float requirement = baseXPRequired * Mathf.Pow(Mathf.Max(1f, xpRequirementMultiplier), fillsCompleted);
        return Mathf.Max(1, Mathf.RoundToInt(requirement));
    }
}
