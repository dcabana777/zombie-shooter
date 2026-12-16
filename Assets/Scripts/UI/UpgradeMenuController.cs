using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeMenuController : MonoBehaviour
{
    private enum UpgradeType
    {
        MaxHealth,
        MoveSpeed,
        AmmoReserves,
        MagazineSize,
        AutomaticFireRate,
        NormalBulletDamage,
        ReloadSpeed,
        ShotgunPellets,
        SniperDamage,

        // Special-only behaviors.
        AllWeaponDamage,
        AutomaticAmmoConservation,
        ShotgunPiercing,
        SniperOverpenetration,
        ExplosiveZombieDeaths
    }

    private enum ChoiceSource
    {
        None,
        NormalLevel,
        SpecialLevel,
        BossSpecial
    }

    [Serializable]
    private class UpgradeDefinition
    {
        public bool enabled = true;
        public UpgradeType type;
        public string title;
        [TextArea(1, 3)] public string description;

        [Tooltip("Used by percentage-based upgrades, or as the explosion radius for Explosive Zombie Deaths.")]
        public float amount = 0.10f;

        [Tooltip("Used by whole-number upgrades. For Explosive Zombie Deaths this is explosion damage.")]
        public int integerAmount = 1;

        [Tooltip("-1 = always available, 0 = automatic rifle, 1 = shotgun, 2 = sniper rifle.")]
        public int requiredWeaponIndex = -1;

        [Tooltip("Legacy convenience: when Max Selections is 0, this limits the special to one selection.")]
        public bool oneTime;

        [Tooltip("Special upgrades only. 0 = unlimited (or 1 when One Time is checked). Values above 0 cap how many times this special can be selected in one run.")]
        [Min(0)] public int maxSelections;

        [Tooltip("Unique key used to track capped/tiered special upgrades across maps.")]
        public string specialId;

        public string DisplayText => string.IsNullOrWhiteSpace(description)
            ? title
            : $"{title}\n{description}";
    }

    [Header("UI")]
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private TMP_Text menuTitleText;
    [SerializeField] private string normalMenuTitle = "CHOOSE AN UPGRADE";
    [SerializeField] private string specialMenuTitle = "CHOOSE A SPECIAL UPGRADE";
    [SerializeField] private Button[] choiceButtons = new Button[3];
    [SerializeField] private TMP_Text[] choiceTexts = new TMP_Text[3];
    [SerializeField] private GameObject[] selectionIndicators = new GameObject[3];
    [SerializeField] private Button confirmButton;

    [Header("Input Safety")]
    [Tooltip("Briefly ignores upgrade-card clicks after the menu opens so the shot that caused a level-up cannot also select an upgrade.")]
    [SerializeField, Min(0f)] private float selectionInputDelay = 0.20f;

    [Header("Normal Upgrade Pool / Balance")]
    [SerializeField] private List<UpgradeDefinition> upgradeDefinitions = new();

    [Header("Special Upgrade Pool / Balance")]
    [SerializeField] private List<UpgradeDefinition> specialUpgradeDefinitions = new();

    [Header("Player References")]
    [SerializeField] private PlayerProgression progression;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerShoot playerShoot;
    [SerializeField] private PlayerAim playerAim;
    [SerializeField] private FirstPersonController firstPersonController;

    private readonly Queue<Action> bossSpecialCallbacks = new();

    private bool isOpen;
    private ChoiceSource currentChoiceSource;
    private bool playerControllerWasEnabled;
    private bool playerAimWasEnabled;
    private bool playerShootWasEnabled;
    private bool firstPersonWasEnabled;

    private UpgradeDefinition selectedUpgrade;
    private int selectedChoiceIndex = -1;
    private float choicesInteractiveAt;

    public bool IsOpen => isOpen;

    private void Awake()
    {
        EnsureDefaultUpgradeDefinitions();
        EnsureDefaultSpecialUpgradeDefinitions();
    }

    private void Reset()
    {
        EnsureDefaultUpgradeDefinitions();
        EnsureDefaultSpecialUpgradeDefinitions();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        EnsureDefaultUpgradeDefinitions();
        EnsureDefaultSpecialUpgradeDefinitions();
    }
#endif

    private void Start()
    {
        ResolveReferences();

        if (upgradePanel != null)
            upgradePanel.SetActive(false);

        if (confirmButton != null)
        {
            confirmButton.onClick.RemoveAllListeners();
            confirmButton.onClick.AddListener(ConfirmSelectedUpgrade);
            confirmButton.interactable = false;
        }

        ClearSelection();

        if (progression != null)
            progression.UpgradeAvailable += HandleUpgradeAvailable;
        else
            Debug.LogWarning("UpgradeMenuController could not find PlayerProgression.", this);
    }

    private void OnDestroy()
    {
        if (progression != null)
            progression.UpgradeAvailable -= HandleUpgradeAvailable;

        if (isOpen)
            Time.timeScale = 1f;
    }

    public void RequestBossSpecialUpgrade(Action onComplete)
    {
        ResolveReferences();

        // If there are no valid special upgrades at all, do not block the transition.
        if (GetAvailableSpecialUpgrades().Count == 0)
        {
            onComplete?.Invoke();
            return;
        }

        bossSpecialCallbacks.Enqueue(onComplete);

        if (!isOpen)
            OpenMenu();
    }

    private void ResolveReferences()
    {
        if (progression == null)
            progression = FindAnyObjectByType<PlayerProgression>();

        if (progression == null)
            return;

        GameObject player = progression.gameObject;
        if (playerHealth == null) playerHealth = player.GetComponent<PlayerHealth>();
        if (playerController == null) playerController = player.GetComponent<PlayerController>();
        if (playerShoot == null) playerShoot = player.GetComponent<PlayerShoot>();
        if (playerAim == null) playerAim = player.GetComponent<PlayerAim>();
        if (firstPersonController == null) firstPersonController = player.GetComponent<FirstPersonController>();
    }

    private void HandleUpgradeAvailable()
    {
        if (!isOpen)
            OpenMenu();
    }

    private bool HasPendingChoice()
    {
        return progression != null &&
               (progression.PendingUpgradeChoices > 0 ||
                progression.PendingSpecialUpgradeChoices > 0 ||
                bossSpecialCallbacks.Count > 0);
    }

    private void OpenMenu()
    {
        if (!HasPendingChoice())
            return;

        isOpen = true;
        StoreAndDisablePlayerControls();
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (upgradePanel != null)
            upgradePanel.SetActive(true);

        choicesInteractiveAt = Time.unscaledTime + selectionInputDelay;
        GenerateChoices();
    }

    private void GenerateChoices()
    {
        if (!HasPendingChoice())
        {
            CloseMenu();
            return;
        }

        List<UpgradeDefinition> available;

        if (progression.PendingUpgradeChoices > 0)
        {
            currentChoiceSource = ChoiceSource.NormalLevel;
            available = GetAvailableNormalUpgrades();
        }
        else if (progression.PendingSpecialUpgradeChoices > 0)
        {
            currentChoiceSource = ChoiceSource.SpecialLevel;
            available = GetAvailableSpecialUpgrades();
        }
        else
        {
            currentChoiceSource = ChoiceSource.BossSpecial;
            available = GetAvailableSpecialUpgrades();
        }

        if (menuTitleText != null)
            menuTitleText.text = currentChoiceSource == ChoiceSource.NormalLevel
                ? normalMenuTitle
                : specialMenuTitle;

        if (available.Count == 0)
        {
            SkipUnavailableChoice();
            return;
        }

        Shuffle(available);
        int count = Mathf.Min(3, available.Count);

        ClearSelection();

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            if (choiceButtons[i] == null)
                continue;

            choiceButtons[i].onClick.RemoveAllListeners();
            bool active = i < count;
            choiceButtons[i].gameObject.SetActive(active);

            if (!active)
                continue;

            UpgradeDefinition choice = available[i];
            if (choiceTexts != null && i < choiceTexts.Length && choiceTexts[i] != null)
                choiceTexts[i].text = GetDisplayText(choice);

            int choiceIndex = i;
            choiceButtons[i].onClick.AddListener(() => SelectChoice(choice, choiceIndex));
        }
    }

    private List<UpgradeDefinition> GetAvailableNormalUpgrades()
    {
        return GetAvailableUpgrades(upgradeDefinitions, false);
    }

    private List<UpgradeDefinition> GetAvailableSpecialUpgrades()
    {
        return GetAvailableUpgrades(specialUpgradeDefinitions, true);
    }

    private List<UpgradeDefinition> GetAvailableUpgrades(List<UpgradeDefinition> source, bool specialPool)
    {
        List<UpgradeDefinition> upgrades = new();
        if (source == null)
            return upgrades;

        foreach (UpgradeDefinition definition in source)
        {
            if (definition == null || !definition.enabled)
                continue;

            if (definition.requiredWeaponIndex >= 0)
            {
                if (playerShoot == null || !playerShoot.IsWeaponUnlocked(definition.requiredWeaponIndex))
                    continue;
            }

            if (specialPool && progression != null && !string.IsNullOrWhiteSpace(definition.specialId))
            {
                int limit = GetSpecialSelectionLimit(definition);
                if (limit > 0 && progression.GetSpecialUpgradeStacks(definition.specialId) >= limit)
                    continue;
            }

            upgrades.Add(definition);
        }

        return upgrades;
    }

    private int GetSpecialSelectionLimit(UpgradeDefinition definition)
    {
        if (definition == null)
            return 0;

        if (definition.maxSelections > 0)
            return definition.maxSelections;

        return definition.oneTime ? 1 : 0;
    }

    private string GetDisplayText(UpgradeDefinition definition)
    {
        if (definition == null)
            return string.Empty;

        string text = definition.DisplayText;
        if (currentChoiceSource == ChoiceSource.NormalLevel || progression == null || string.IsNullOrWhiteSpace(definition.specialId))
            return text;

        int limit = GetSpecialSelectionLimit(definition);
        if (limit <= 1)
            return text;

        int nextTier = Mathf.Clamp(progression.GetSpecialUpgradeStacks(definition.specialId) + 1, 1, limit);
        return $"{text}\nTier {nextTier}/{limit}";
    }

    private void SelectChoice(UpgradeDefinition definition, int choiceIndex)
    {
        // The click that fired the killing shot can still be in progress when the
        // menu appears. Ignore card clicks for a brief unscaled-time window.
        if (Time.unscaledTime < choicesInteractiveAt)
            return;

        selectedUpgrade = definition;
        selectedChoiceIndex = choiceIndex;
        UpdateSelectionIndicators();

        if (confirmButton != null)
            confirmButton.interactable = selectedUpgrade != null;
    }

    private void ConfirmSelectedUpgrade()
    {
        if (selectedUpgrade == null)
            return;

        UpgradeDefinition definition = selectedUpgrade;

        GameAudioController.PlayUpgradeSelect();
        ApplyUpgrade(definition);

        bool selectedSpecial = currentChoiceSource != ChoiceSource.NormalLevel;
        if (selectedSpecial && progression != null && !string.IsNullOrWhiteSpace(definition.specialId))
            progression.RegisterSpecialUpgrade(definition.specialId);

        Action completion = ConsumeCurrentChoice();

        if (HasPendingChoice())
        {
            GenerateChoices();
        }
        else
        {
            CloseMenu();
            completion?.Invoke();
        }
    }

    private void ClearSelection()
    {
        selectedUpgrade = null;
        selectedChoiceIndex = -1;

        if (confirmButton != null)
            confirmButton.interactable = false;

        UpdateSelectionIndicators();
    }

    private void UpdateSelectionIndicators()
    {
        if (selectionIndicators == null)
            return;

        for (int i = 0; i < selectionIndicators.Length; i++)
        {
            if (selectionIndicators[i] != null)
                selectionIndicators[i].SetActive(i == selectedChoiceIndex);
        }
    }

    private Action ConsumeCurrentChoice()
    {
        switch (currentChoiceSource)
        {
            case ChoiceSource.NormalLevel:
                progression?.ConsumeUpgradeChoice();
                break;

            case ChoiceSource.SpecialLevel:
                progression?.ConsumeSpecialUpgradeChoice();
                break;

            case ChoiceSource.BossSpecial:
                return bossSpecialCallbacks.Count > 0 ? bossSpecialCallbacks.Dequeue() : null;
        }

        return null;
    }

    private void SkipUnavailableChoice()
    {
        Action completion = ConsumeCurrentChoice();

        if (HasPendingChoice())
        {
            GenerateChoices();
        }
        else
        {
            CloseMenu();
            completion?.Invoke();
        }
    }

    private void ApplyUpgrade(UpgradeDefinition definition)
    {
        float amount = Mathf.Max(0f, definition.amount);
        int integerAmount = Mathf.Max(1, definition.integerAmount);

        switch (definition.type)
        {
            case UpgradeType.MaxHealth:
                playerHealth?.IncreaseMaximumHealth(amount);
                break;
            case UpgradeType.MoveSpeed:
                playerController?.IncreaseMoveSpeed(amount);
                break;
            case UpgradeType.AmmoReserves:
                playerShoot?.IncreaseMaxReserveAmmo(amount);
                break;
            case UpgradeType.MagazineSize:
                playerShoot?.IncreaseMaxMagazineSize(amount);
                break;
            case UpgradeType.AutomaticFireRate:
                playerShoot?.IncreaseAutomaticFireRate(amount);
                break;
            case UpgradeType.NormalBulletDamage:
                playerShoot?.IncreaseNormalBulletDamage(amount);
                break;
            case UpgradeType.ReloadSpeed:
                playerShoot?.ReduceReloadTimes(amount);
                break;
            case UpgradeType.ShotgunPellets:
                playerShoot?.IncreaseShotgunPellets(integerAmount);
                break;
            case UpgradeType.SniperDamage:
                playerShoot?.IncreaseSniperDamage(amount);
                break;
            case UpgradeType.AllWeaponDamage:
                playerShoot?.IncreaseAllBulletDamage(amount);
                break;
            case UpgradeType.AutomaticAmmoConservation:
                playerShoot?.IncreaseAutomaticAmmoConservationChance(amount);
                break;
            case UpgradeType.ShotgunPiercing:
                playerShoot?.IncreaseShotgunPierceTargets(integerAmount);
                break;
            case UpgradeType.SniperOverpenetration:
                playerShoot?.IncreaseSniperPierceTargets(integerAmount);
                break;
            case UpgradeType.ExplosiveZombieDeaths:
                progression?.EnableExplosiveZombieDeaths(amount, integerAmount);
                break;
        }
    }

    private void CloseMenu()
    {
        isOpen = false;
        currentChoiceSource = ChoiceSource.None;
        ClearSelection();

        if (upgradePanel != null)
            upgradePanel.SetActive(false);

        Time.timeScale = 1f;
        RestorePlayerControls();

        if (firstPersonController != null && firstPersonController.IsFirstPerson)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void StoreAndDisablePlayerControls()
    {
        if (playerController != null)
        {
            playerControllerWasEnabled = playerController.enabled;
            playerController.enabled = false;
        }

        if (playerAim != null)
        {
            playerAimWasEnabled = playerAim.enabled;
            playerAim.enabled = false;
        }

        if (playerShoot != null)
        {
            playerShootWasEnabled = playerShoot.enabled;
            playerShoot.enabled = false;
        }

        if (firstPersonController != null)
        {
            firstPersonWasEnabled = firstPersonController.enabled;
            firstPersonController.enabled = false;
        }
    }

    private void RestorePlayerControls()
    {
        if (playerController != null) playerController.enabled = playerControllerWasEnabled;
        if (playerAim != null) playerAim.enabled = playerAimWasEnabled;
        if (playerShoot != null) playerShoot.enabled = playerShootWasEnabled;
        if (firstPersonController != null) firstPersonController.enabled = firstPersonWasEnabled;
    }

    private void EnsureDefaultUpgradeDefinitions()
    {
        if (upgradeDefinitions != null && upgradeDefinitions.Count > 0)
            return;

        upgradeDefinitions = new List<UpgradeDefinition>
        {
            Make(UpgradeType.MaxHealth, "MAX HEALTH", "+20% maximum health", 0.20f),
            Make(UpgradeType.MoveSpeed, "MOVE SPEED", "+10% movement speed", 0.10f),
            Make(UpgradeType.AmmoReserves, "AMMO RESERVES", "+25% maximum reserve ammo", 0.25f),
            Make(UpgradeType.MagazineSize, "MAGAZINE SIZE", "+20% magazine capacity", 0.20f),
            Make(UpgradeType.AutomaticFireRate, "AUTO RIFLE FIRE RATE", "+15% fire rate", 0.15f),
            Make(UpgradeType.NormalBulletDamage, "BULLET DAMAGE", "+20% automatic rifle and shotgun damage", 0.20f),
            Make(UpgradeType.ReloadSpeed, "RELOAD SPEED", "15% faster reloads", 0.15f),
            Make(UpgradeType.ShotgunPellets, "SHOTGUN PELLETS", "+1 pellet per shot", 0f, 1, 1),
            Make(UpgradeType.SniperDamage, "SNIPER DAMAGE", "+25% sniper damage", 0.25f, 1, 2)
        };
    }

    private void EnsureDefaultSpecialUpgradeDefinitions()
    {
        if (specialUpgradeDefinitions != null && specialUpgradeDefinitions.Count > 0)
            return;

        specialUpgradeDefinitions = new List<UpgradeDefinition>
        {
            MakeSpecial(UpgradeType.AutomaticAmmoConservation, "AMMO CYCLER", "+25 percentage-point chance for Automatic Rifle shots to not consume ammunition", 0.25f, 1, 0, false, "auto_ammo_cycler", 2),
            MakeSpecial(UpgradeType.ShotgunPiercing, "PIERCING BUCKSHOT", "+1 zombie penetration per shotgun pellet", 0f, 1, 1, false, "shotgun_piercing", 2),
            MakeSpecial(UpgradeType.SniperOverpenetration, "OVERPENETRATION", "+1 additional sniper penetration", 0f, 1, 2, false, "sniper_overpenetration", 2),
            MakeSpecial(UpgradeType.ExplosiveZombieDeaths, "VOLATILE CORPSES", "Killed zombies explode; each tier adds 25 damage and 1.75 radius", 1.75f, 25, -1, false, "volatile_corpses", 2),

            // Repeatable fallback specials ensure the pool never permanently runs dry.
            MakeSpecial(UpgradeType.AllWeaponDamage, "BALLISTIC OVERDRIVE", "+35% damage to all weapons", 0.35f),
            MakeSpecial(UpgradeType.MaxHealth, "EMERGENCY PLATING", "+35% maximum health", 0.35f),
            MakeSpecial(UpgradeType.AmmoReserves, "DEEP RESERVES", "+50% maximum reserve ammunition", 0.50f)
        };
    }

    private static UpgradeDefinition Make(
        UpgradeType type,
        string title,
        string description,
        float amount,
        int integerAmount = 1,
        int requiredWeaponIndex = -1)
    {
        return new UpgradeDefinition
        {
            type = type,
            title = title,
            description = description,
            amount = amount,
            integerAmount = integerAmount,
            requiredWeaponIndex = requiredWeaponIndex
        };
    }

    private static UpgradeDefinition MakeSpecial(
        UpgradeType type,
        string title,
        string description,
        float amount,
        int integerAmount = 1,
        int requiredWeaponIndex = -1,
        bool oneTime = false,
        string specialId = null,
        int maxSelections = 0)
    {
        return new UpgradeDefinition
        {
            type = type,
            title = title,
            description = description,
            amount = amount,
            integerAmount = integerAmount,
            requiredWeaponIndex = requiredWeaponIndex,
            oneTime = oneTime,
            maxSelections = maxSelections,
            specialId = specialId
        };
    }

    private static void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
