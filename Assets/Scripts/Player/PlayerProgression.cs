using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerProgression : MonoBehaviour
{
    [Header("XP")]
    [SerializeField] private int baseXPRequired = 100;
    [SerializeField] private float xpRequirementMultiplier = 1.25f;

    [Header("Level Up")]
    [SerializeField, Range(0f, 1f)] private float healPercentOnLevelUp = 0.20f;

    [Header("Special Upgrade Levels")]
    [Tooltip("0 disables level-based special upgrades. With 5/5, displayed levels 5, 10, 15... grant one special choice.")]
    [SerializeField, Min(0)] private int firstSpecialUpgradeLevel = 5;
    [SerializeField, Min(0)] private int specialUpgradeLevelInterval = 5;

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
    private int pendingSpecialUpgradeChoices;
    private int xpRequired;

    private readonly Dictionary<string, int> specialUpgradeStacks = new();

    private bool explosiveZombieDeaths;
    private float zombieExplosionRadius;
    private int zombieExplosionDamage;

    public int CurrentXP => currentXP;
    public int TotalXP => totalXP;
    public int UpgradeCount => upgradeCount;
    public int DisplayLevel => upgradeCount + 1;
    public int PendingUpgradeChoices => pendingUpgradeChoices;
    public int PendingSpecialUpgradeChoices => pendingSpecialUpgradeChoices;
    public int XPRequired => xpRequired;

    public bool ExplosiveZombieDeaths => explosiveZombieDeaths;
    public float ZombieExplosionRadius => zombieExplosionRadius;
    public int ZombieExplosionDamage => zombieExplosionDamage;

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

        bool gainedAnyChoice = false;

        while (currentXP >= xpRequired)
        {
            currentXP -= xpRequired;
            upgradeCount++;
            pendingUpgradeChoices++;
            gainedAnyChoice = true;

            playerHealth?.HealPercent(healPercentOnLevelUp);
            HandleWeaponUnlocks();

            if (ShouldGrantLevelSpecial(DisplayLevel))
                pendingSpecialUpgradeChoices++;

            xpRequired = CalculateXPRequirement(upgradeCount);
        }

        ProgressChanged?.Invoke(currentXP, xpRequired, totalXP, DisplayLevel);

        if (gainedAnyChoice)
        {
            GameAudioController.PlayLevelUp();
            UpgradeAvailable?.Invoke();
        }
    }

    public void ConsumeUpgradeChoice()
    {
        if (pendingUpgradeChoices > 0)
            pendingUpgradeChoices--;
    }

    public void ConsumeSpecialUpgradeChoice()
    {
        if (pendingSpecialUpgradeChoices > 0)
            pendingSpecialUpgradeChoices--;
    }

    public int GetSpecialUpgradeStacks(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return 0;

        return specialUpgradeStacks.TryGetValue(id, out int count) ? count : 0;
    }

    public bool HasSpecialUpgrade(string id)
    {
        return GetSpecialUpgradeStacks(id) > 0;
    }

    public int RegisterSpecialUpgrade(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return 0;

        int newCount = GetSpecialUpgradeStacks(id) + 1;
        specialUpgradeStacks[id] = newCount;
        return newCount;
    }

    /// <summary>
    /// Adds another tier to the explosive-death effect. Values are per-tier increments.
    /// </summary>
    public void EnableExplosiveZombieDeaths(float radiusIncrease, int damageIncrease)
    {
        explosiveZombieDeaths = true;
        zombieExplosionRadius = Mathf.Max(0.1f, zombieExplosionRadius + Mathf.Max(0f, radiusIncrease));
        zombieExplosionDamage = Mathf.Max(1, zombieExplosionDamage + Mathf.Max(0, damageIncrease));
    }

    private bool ShouldGrantLevelSpecial(int displayedLevel)
    {
        if (firstSpecialUpgradeLevel <= 0 || specialUpgradeLevelInterval <= 0)
            return false;

        if (displayedLevel < firstSpecialUpgradeLevel)
            return false;

        return (displayedLevel - firstSpecialUpgradeLevel) % specialUpgradeLevelInterval == 0;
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

    public void CaptureRunState(RunManager.PlayerProgressionState state)
    {
        if (state == null)
            return;

        state.currentXP = currentXP;
        state.totalXP = totalXP;
        state.upgradeCount = upgradeCount;
        state.pendingNormalChoices = pendingUpgradeChoices;
        state.pendingSpecialChoices = pendingSpecialUpgradeChoices;
        state.specialUpgradeStacks = new List<RunManager.SpecialUpgradeStackState>();
        foreach (KeyValuePair<string, int> pair in specialUpgradeStacks)
        {
            state.specialUpgradeStacks.Add(new RunManager.SpecialUpgradeStackState
            {
                id = pair.Key,
                count = pair.Value
            });
        }
        state.explosiveZombieDeaths = explosiveZombieDeaths;
        state.zombieExplosionRadius = zombieExplosionRadius;
        state.zombieExplosionDamage = zombieExplosionDamage;
    }

    public void ApplyRunState(RunManager.PlayerProgressionState state)
    {
        if (state == null)
            return;

        currentXP = Mathf.Max(0, state.currentXP);
        totalXP = Mathf.Max(0, state.totalXP);
        upgradeCount = Mathf.Max(0, state.upgradeCount);
        pendingUpgradeChoices = Mathf.Max(0, state.pendingNormalChoices);
        pendingSpecialUpgradeChoices = Mathf.Max(0, state.pendingSpecialChoices);

        specialUpgradeStacks.Clear();
        if (state.specialUpgradeStacks != null)
        {
            foreach (RunManager.SpecialUpgradeStackState stack in state.specialUpgradeStacks)
            {
                if (stack != null && !string.IsNullOrWhiteSpace(stack.id) && stack.count > 0)
                    specialUpgradeStacks[stack.id] = stack.count;
            }
        }

        explosiveZombieDeaths = state.explosiveZombieDeaths;
        zombieExplosionRadius = Mathf.Max(0f, state.zombieExplosionRadius);
        zombieExplosionDamage = Mathf.Max(0, state.zombieExplosionDamage);

        xpRequired = CalculateXPRequirement(upgradeCount);
        HandleWeaponUnlocks();
        ProgressChanged?.Invoke(currentXP, xpRequired, totalXP, DisplayLevel);

        if (pendingUpgradeChoices > 0 || pendingSpecialUpgradeChoices > 0)
            UpgradeAvailable?.Invoke();
    }
}
