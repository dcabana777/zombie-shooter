using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays player health and the currently equipped weapon/ammo.
/// Put this on the HUD root under the Gameplay Canvas.
/// </summary>
public class GameHUD : MonoBehaviour
{
    [Header("Gameplay References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerShoot playerShoot;
    [SerializeField] private PlayerProgression progression;

    [Header("Health UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TMP_Text healthText;

    [Header("XP / Score UI")]
    [SerializeField] private Slider xpSlider;
    [SerializeField] private TMP_Text xpText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text scoreText;

    [Header("Weapon UI")]
    [SerializeField] private TMP_Text weaponText;
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private TMP_Text reloadText;

    private void Start()
    {
        if (playerHealth == null)
            playerHealth = FindAnyObjectByType<PlayerHealth>();

        if (playerShoot == null)
            playerShoot = FindAnyObjectByType<PlayerShoot>();

        if (progression == null)
            progression = FindAnyObjectByType<PlayerProgression>();

        if (playerHealth != null)
        {
            playerHealth.HealthChanged += OnHealthChanged;
            OnHealthChanged(playerHealth.CurrentHealth, playerHealth.MaximumHealth);
        }
        else
        {
            Debug.LogWarning("GameHUD could not find PlayerHealth.", this);
        }

        if (progression != null)
        {
            progression.ProgressChanged += OnProgressChanged;
            OnProgressChanged(progression.CurrentXP, progression.XPRequired, progression.TotalXP, progression.DisplayLevel);
        }

        RefreshWeaponDisplay();
    }

    private void Update()
    {
        // Weapon switching, firing, reloading, and ammo pickups can all change this data,
        // so polling the small HUD once per frame keeps integration simple and reliable.
        RefreshWeaponDisplay();
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.HealthChanged -= OnHealthChanged;

        if (progression != null)
            progression.ProgressChanged -= OnProgressChanged;
    }

    private void OnHealthChanged(int current, int maximum)
    {
        if (healthSlider != null)
        {
            healthSlider.minValue = 0f;
            healthSlider.maxValue = maximum;
            healthSlider.value = current;
        }

        if (healthText != null)
            healthText.text = $"{current} / {maximum}";
    }

    private void OnProgressChanged(int currentXP, int requiredXP, int totalXP, int displayLevel)
    {
        if (xpSlider != null)
        {
            xpSlider.minValue = 0f;
            xpSlider.maxValue = requiredXP;
            xpSlider.value = currentXP;
        }

        if (xpText != null)
            xpText.text = $"{currentXP} / {requiredXP}";

        if (levelText != null)
            levelText.text = $"Level {displayLevel}";

        if (scoreText != null)
            scoreText.text = $"Score: {totalXP}";
    }

    private void RefreshWeaponDisplay()
    {
        if (playerShoot == null)
            return;

        if (weaponText != null)
            weaponText.text = playerShoot.CurrentWeaponName;

        if (ammoText != null)
            ammoText.text = $"{playerShoot.CurrentAmmo} / {playerShoot.ReserveAmmo}";

        if (reloadText != null)
            reloadText.gameObject.SetActive(playerShoot.IsReloading);
    }
}
