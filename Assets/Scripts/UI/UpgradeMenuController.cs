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
        MagazineSize,
        AmmoReserves,
        AutomaticFireRate,
        NormalBulletDamage,
        ReloadSpeed,
        ShotgunPellets,
        SniperDamage
    }

    [Header("UI")]
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private Button[] choiceButtons = new Button[3];
    [SerializeField] private TMP_Text[] choiceTexts = new TMP_Text[3];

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
        List<UpgradeType> available = GetAvailableUpgrades();

        for (int i = available.Count - 1; i > 0; i--)
        {
            int swapIndex = Random.Range(0, i + 1);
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

            UpgradeType choice = available[i];
            if (choiceTexts != null && i < choiceTexts.Length && choiceTexts[i] != null)
                choiceTexts[i].text = GetDescription(choice);

            choiceButtons[i].onClick.AddListener(() => SelectUpgrade(choice));
        }
    }

    private List<UpgradeType> GetAvailableUpgrades()
    {
        List<UpgradeType> upgrades = new()
        {
            UpgradeType.MaxHealth,
            UpgradeType.MoveSpeed,
            UpgradeType.MagazineSize,
            UpgradeType.AmmoReserves,
            UpgradeType.AutomaticFireRate,
            UpgradeType.NormalBulletDamage,
            UpgradeType.ReloadSpeed
        };

        if (playerShoot != null && playerShoot.IsWeaponUnlocked(1))
            upgrades.Add(UpgradeType.ShotgunPellets);

        if (playerShoot != null && playerShoot.IsWeaponUnlocked(2))
            upgrades.Add(UpgradeType.SniperDamage);

        return upgrades;
    }

    private string GetDescription(UpgradeType type)
    {
        return type switch
        {
            UpgradeType.MaxHealth => "MAX HEALTH\n+20% maximum health",
            UpgradeType.MoveSpeed => "MOVE SPEED\n+10% movement speed",
            UpgradeType.MagazineSize => "MAG SIZE\n+25% magazine size",
            UpgradeType.AmmoReserves => "AMMO RESERVES\n+25% maximum reserve ammo",
            UpgradeType.AutomaticFireRate => "AUTO RIFLE FIRE RATE\n+15% fire rate",
            UpgradeType.NormalBulletDamage => "BULLET DAMAGE\n+20% automatic rifle and shotgun damage",
            UpgradeType.ReloadSpeed => "RELOAD SPEED\n15% faster reloads",
            UpgradeType.ShotgunPellets => "SHOTGUN PELLETS\n+1 pellet per shot",
            UpgradeType.SniperDamage => "SNIPER DAMAGE\n+25% piercing rifle damage",
            _ => type.ToString()
        };
    }

    private void SelectUpgrade(UpgradeType type)
    {
        ApplyUpgrade(type);
        progression.ConsumeUpgradeChoice();

        if (progression.PendingUpgradeChoices > 0)
            GenerateChoices();
        else
            CloseMenu();
    }

    private void ApplyUpgrade(UpgradeType type)
    {
        switch (type)
        {
            case UpgradeType.MaxHealth:
                playerHealth?.IncreaseMaximumHealth(0.20f);
                break;
            case UpgradeType.MoveSpeed:
                playerController?.IncreaseMoveSpeed(0.10f);
                break;
            case UpgradeType.MagazineSize:
                playerShoot?.IncreaseMaxMagazineSize(0.25f);
                break;
            case UpgradeType.AmmoReserves:
                playerShoot?.IncreaseMaxReserveAmmo(0.25f);
                break;
            case UpgradeType.AutomaticFireRate:
                playerShoot?.IncreaseAutomaticFireRate(0.15f);
                break;
            case UpgradeType.NormalBulletDamage:
                playerShoot?.IncreaseNormalBulletDamage(0.20f);
                break;
            case UpgradeType.ReloadSpeed:
                playerShoot?.ReduceReloadTimes(0.15f);
                break;
            case UpgradeType.ShotgunPellets:
                playerShoot?.IncreaseShotgunPellets(1);
                break;
            case UpgradeType.SniperDamage:
                playerShoot?.IncreaseSniperDamage(0.25f);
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
}
