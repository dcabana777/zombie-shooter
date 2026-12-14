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
        SniperDamage
    }

    [Serializable]
    private class UpgradeDefinition
    {
        public bool enabled = true;
        public UpgradeType type;
        public string title;
        [TextArea(1, 3)] public string description;

        [Tooltip("Used by percentage-based upgrades. 0.20 means +20%; reload speed uses 0.15 for 15% faster.")]
        public float amount = 0.10f;

        [Tooltip("Used by whole-number upgrades such as shotgun pellet count.")]
        public int integerAmount = 1;

        [Tooltip("-1 = always available, 0 = automatic rifle, 1 = shotgun, 2 = piercing rifle.")]
        public int requiredWeaponIndex = -1;

        public string DisplayText => string.IsNullOrWhiteSpace(description)
            ? title
            : $"{title}\n{description}";
    }

    [Header("UI")]
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private Button[] choiceButtons = new Button[3];
    [SerializeField] private TMP_Text[] choiceTexts = new TMP_Text[3];

    [Header("Upgrade Pool / Balance")]
    [Tooltip("These entries control which upgrades can appear and their balance values. New behavior types still require code, but normal tuning no longer does.")]
    [SerializeField] private List<UpgradeDefinition> upgradeDefinitions = new();

    [Header("Player References")]
    [SerializeField] private PlayerProgression progression;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerShoot playerShoot;
    [SerializeField] private PlayerAim playerAim;
    [SerializeField] private FirstPersonController firstPersonController;

    private bool isOpen;
    private bool playerControllerWasEnabled;
    private bool playerAimWasEnabled;
    private bool playerShootWasEnabled;
    private bool firstPersonWasEnabled;

    public bool IsOpen => isOpen;

    private void Awake()
    {
        EnsureDefaultUpgradeDefinitions();
    }

    private void Reset()
    {
        EnsureDefaultUpgradeDefinitions();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        EnsureDefaultUpgradeDefinitions();
    }
#endif

    private void Start()
    {
        ResolveReferences();

        if (upgradePanel != null)
            upgradePanel.SetActive(false);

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

    private void OpenMenu()
    {
        if (progression == null || progression.PendingUpgradeChoices <= 0)
            return;

        isOpen = true;
        StoreAndDisablePlayerControls();
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (upgradePanel != null)
            upgradePanel.SetActive(true);

        GenerateChoices();
    }

    private void GenerateChoices()
    {
        List<UpgradeDefinition> available = GetAvailableUpgrades();

        for (int i = available.Count - 1; i > 0; i--)
        {
            int swapIndex = UnityEngine.Random.Range(0, i + 1);
            (available[i], available[swapIndex]) = (available[swapIndex], available[i]);
        }

        int count = Mathf.Min(3, available.Count);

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
                choiceTexts[i].text = choice.DisplayText;

            choiceButtons[i].onClick.AddListener(() => SelectUpgrade(choice));
        }
    }

    private List<UpgradeDefinition> GetAvailableUpgrades()
    {
        List<UpgradeDefinition> upgrades = new();

        foreach (UpgradeDefinition definition in upgradeDefinitions)
        {
            if (definition == null || !definition.enabled)
                continue;

            if (definition.requiredWeaponIndex >= 0)
            {
                if (playerShoot == null || !playerShoot.IsWeaponUnlocked(definition.requiredWeaponIndex))
                    continue;
            }

            upgrades.Add(definition);
        }

        return upgrades;
    }

    private void SelectUpgrade(UpgradeDefinition definition)
    {
        ApplyUpgrade(definition);
        progression.ConsumeUpgradeChoice();

        if (progression.PendingUpgradeChoices > 0)
            GenerateChoices();
        else
            CloseMenu();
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
        }
    }

    private void CloseMenu()
    {
        isOpen = false;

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
            Make(UpgradeType.SniperDamage, "SNIPER DAMAGE", "+25% piercing rifle damage", 0.25f, 1, 2)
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
}
