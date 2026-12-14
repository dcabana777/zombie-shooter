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

    [Header("Health UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TMP_Text healthText;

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

        if (playerHealth != null)
        {
            playerHealth.HealthChanged += OnHealthChanged;
            OnHealthChanged(playerHealth.CurrentHealth, playerHealth.MaximumHealth);
        }
        else
        {
            Debug.LogWarning("GameHUD could not find PlayerHealth.", this);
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
