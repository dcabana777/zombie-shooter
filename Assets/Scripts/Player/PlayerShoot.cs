using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(100)]
public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private Weapon[] weapons;
    [SerializeField] private GameObject muzzleFlashPrefab;

    [Header("Progression Damage")]
    [SerializeField] private int normalBulletDamage = 25;
    [SerializeField] private int sniperBulletDamage = 100;
    [Header("Ammo Pickups")]
    [SerializeField, Range(0.01f, 1f)] private float ammoPickupReserveFraction = 0.25f;

    [Header("Special Upgrade Runtime")]
    [SerializeField, Range(0f, 1f)] private float automaticAmmoConservationChance;
    [SerializeField, Min(1)] private int shotgunPierceTargets = 1;
    [SerializeField, Min(1)] private int baseSniperPierceTargets = 3;
    [SerializeField, Min(0)] private int sniperBonusPierceTargets;

    private int currentWeaponIndex;
    private bool isReloading;
    private float nextFireTime;
    private bool shootRequested;
    private bool[] unlockedWeapons;

    private FirstPersonController firstPersonController;
    private PlayerAim playerAim;
    private Camera mainCamera;

    private Weapon currentWeaponObject => weapons[currentWeaponIndex];
    private WeaponData currentWeapon => currentWeaponObject.Data;

    public int CurrentWeaponIndex => currentWeaponIndex;
    public string CurrentWeaponName => currentWeapon != null ? currentWeapon.weaponName : string.Empty;
    public int CurrentAmmo => currentWeapon != null ? currentWeapon.currentAmmo : 0;
    public int ReserveAmmo => currentWeapon != null ? currentWeapon.reserveAmmo : 0;
    public int MagazineSize => currentWeapon != null ? currentWeapon.magSize : 0;
    public int MaxReserveAmmo => currentWeapon != null ? currentWeapon.maxReserveAmmo : 0;
    public bool IsReloading => isReloading;
    public int NormalBulletDamage => normalBulletDamage;
    public int SniperBulletDamage => sniperBulletDamage;

    private void Awake()
    {
        firstPersonController = GetComponent<FirstPersonController>();
        playerAim = GetComponent<PlayerAim>();
        mainCamera = Camera.main;
        EnsureUnlockArray();
    }

    private void Start()
    {
        if (weapons == null || weapons.Length == 0)
            return;

        foreach (Weapon weapon in weapons)
        {
            if (weapon == null || weapon.Data == null || weapon.FirePoint == null)
            {
                Debug.LogError("Weapon configuration is incomplete.", this);
                enabled = false;
                return;
            }
        }

        for (int i = 0; i < weapons.Length; i++)
        {
            weapons[i].Data.currentAmmo = weapons[i].Data.magSize;
            weapons[i].gameObject.SetActive(i == currentWeaponIndex && IsWeaponUnlocked(i));
        }
    }

    private void Update()
    {
        if (Mouse.current == null || Keyboard.current == null || weapons == null || weapons.Length == 0)
            return;

        if (isReloading)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame) SwitchWeapon(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) SwitchWeapon(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) SwitchWeapon(2);

        if (Keyboard.current.rKey.wasPressedThisFrame && currentWeapon.currentAmmo < currentWeapon.magSize && currentWeapon.reserveAmmo > 0)
        {
            StartCoroutine(Reload());
            return;
        }

        if (Mouse.current.leftButton.isPressed && Time.time >= nextFireTime && currentWeapon.currentAmmo > 0)
            shootRequested = true;
        else if (Mouse.current.leftButton.wasPressedThisFrame && currentWeapon.currentAmmo <= 0)
            GameAudioController.PlayEmptyClick(currentWeapon.emptyClickSounds);
    }

    private void LateUpdate()
    {
        if (!shootRequested)
            return;

        Shoot();
        nextFireTime = Time.time + 1f / currentWeapon.fireRate;
        shootRequested = false;
    }

    private void EnsureUnlockArray()
    {
        if (weapons == null)
            return;

        if (unlockedWeapons == null || unlockedWeapons.Length != weapons.Length)
        {
            unlockedWeapons = new bool[weapons.Length];
            if (unlockedWeapons.Length > 0)
                unlockedWeapons[0] = true;
        }
    }

    public bool IsWeaponUnlocked(int weaponIndex)
    {
        EnsureUnlockArray();
        return unlockedWeapons != null && weaponIndex >= 0 && weaponIndex < unlockedWeapons.Length && unlockedWeapons[weaponIndex];
    }

    public bool UnlockWeapon(int weaponIndex)
    {
        EnsureUnlockArray();

        if (unlockedWeapons == null || weaponIndex < 0 || weaponIndex >= unlockedWeapons.Length)
            return false;

        if (unlockedWeapons[weaponIndex])
            return false;

        unlockedWeapons[weaponIndex] = true;
        Debug.Log($"Unlocked weapon: {weapons[weaponIndex].Data.weaponName}", this);
        return true;
    }

    private void SwitchWeapon(int weaponIndex)
    {
        if (weaponIndex < 0 || weaponIndex >= weapons.Length || !IsWeaponUnlocked(weaponIndex))
            return;

        if (weaponIndex == currentWeaponIndex)
            return;

        currentWeaponObject.gameObject.SetActive(false);
        currentWeaponIndex = weaponIndex;
        currentWeaponObject.gameObject.SetActive(true);
    }

    public bool AddAmmo()
    {
        if (currentWeapon.reserveAmmo >= currentWeapon.maxReserveAmmo)
            return false;

        int ammoNeeded = currentWeapon.maxReserveAmmo - currentWeapon.reserveAmmo;

        int pickupAmount = Mathf.Max(1, Mathf.CeilToInt(currentWeapon.maxReserveAmmo * ammoPickupReserveFraction));

        int ammoAmount = Mathf.Min(pickupAmount, ammoNeeded);

        currentWeapon.reserveAmmo += ammoAmount;
        return true;
    }

    private void Shoot()
    {
        Transform firePoint = currentWeaponObject.FirePoint;

        if (muzzleFlashPrefab != null)
            Instantiate(muzzleFlashPrefab, firePoint.position, firePoint.rotation);

        Quaternion aimRotation = firePoint.rotation;

        if (firstPersonController != null && firstPersonController.IsFirstPerson && mainCamera != null)
        {
            Vector3 targetPoint = mainCamera.transform.position + mainCamera.transform.forward * 50f;
            aimRotation = Quaternion.LookRotation(targetPoint - firePoint.position);
        }
        else if (playerAim != null && playerAim.TryGetAimPoint(out Vector3 targetPoint))
        {
            Vector3 aimDirection = targetPoint - firePoint.position;
            aimDirection.y = 0f;

            if (aimDirection.sqrMagnitude > 0.0001f)
                aimRotation = Quaternion.LookRotation(aimDirection);
        }

        int pelletCount = Mathf.Max(1, currentWeapon.pelletsPerShot);

        for (int i = 0; i < pelletCount; i++)
        {
            float angle = 0f;
            if (pelletCount > 1)
                angle = -currentWeapon.spreadAngle / 2f + (currentWeapon.spreadAngle / (pelletCount - 1)) * i;

            Quaternion bulletRotation = aimRotation * Quaternion.Euler(0f, angle, 0f);
            GameObject projectile = Instantiate(currentWeapon.bulletPrefab, firePoint.position, bulletRotation);

            Bullet bullet = projectile.GetComponent<Bullet>();
            if (bullet != null)
            {
                bullet.SetDamage(currentWeaponIndex == 2 ? sniperBulletDamage : normalBulletDamage);

                if (currentWeaponIndex == 1 && shotgunPierceTargets > 1)
                    bullet.SetPiercing(shotgunPierceTargets);
                else if (currentWeaponIndex == 2)
                    bullet.SetPiercing(baseSniperPierceTargets + sniperBonusPierceTargets);
            }
        }

        bool conserveAmmo = currentWeaponIndex == 0 &&
                            automaticAmmoConservationChance > 0f &&
                            Random.value < automaticAmmoConservationChance;

        if (!conserveAmmo)
            currentWeapon.currentAmmo--;

        GameAudioController.PlayWeaponFire(currentWeapon.fireSounds);
    }

    private IEnumerator Reload()
    {
        isReloading = true;
        GameAudioController.PlayWeaponReload(currentWeapon.reloadSounds);
        yield return new WaitForSeconds(currentWeapon.reloadTime);

        int ammoNeeded = currentWeapon.magSize - currentWeapon.currentAmmo;
        int ammoToReload = Mathf.Min(ammoNeeded, currentWeapon.reserveAmmo);
        currentWeapon.currentAmmo += ammoToReload;
        currentWeapon.reserveAmmo -= ammoToReload;
        isReloading = false;
    }

    public void IncreaseAutomaticFireRate(float fraction)
    {
        if (weapons != null && weapons.Length > 0 && fraction > 0f)
            weapons[0].Data.fireRate *= 1f + fraction;
    }

    public void IncreaseShotgunPellets(int amount)
    {
        if (weapons != null && weapons.Length > 1 && amount > 0)
            weapons[1].Data.pelletsPerShot += amount;
    }

    public void IncreaseNormalBulletDamage(float fraction)
    {
        if (fraction > 0f)
            normalBulletDamage = Mathf.Max(normalBulletDamage + 1, Mathf.CeilToInt(normalBulletDamage * (1f + fraction)));
    }

    public void IncreaseSniperDamage(float fraction)
    {
        if (fraction > 0f)
            sniperBulletDamage = Mathf.Max(sniperBulletDamage + 1, Mathf.CeilToInt(sniperBulletDamage * (1f + fraction)));
    }

    public void IncreaseAllBulletDamage(float fraction)
    {
        IncreaseNormalBulletDamage(fraction);
        IncreaseSniperDamage(fraction);
    }

    public void ReduceReloadTimes(float fraction)
    {
        if (weapons == null || fraction <= 0f)
            return;

        foreach (Weapon weapon in weapons)
        {
            if (weapon?.Data != null)
                weapon.Data.reloadTime = Mathf.Max(0.1f, weapon.Data.reloadTime * (1f - fraction));
        }
    }

    public void IncreaseMaxReserveAmmo(float fraction)
    {
        if (weapons == null || fraction <= 0f)
            return;

        foreach (Weapon weapon in weapons)
        {
            if (weapon?.Data == null)
                continue;

            int oldMaximum = weapon.Data.maxReserveAmmo;
            int newMaximum = Mathf.Max(oldMaximum + 1, Mathf.CeilToInt(oldMaximum * (1f + fraction)));
            int increase = newMaximum - oldMaximum;

            weapon.Data.maxReserveAmmo = newMaximum;
            weapon.Data.reserveAmmo = Mathf.Min(newMaximum, weapon.Data.reserveAmmo + increase);
        }
    }

    public void IncreaseMaxMagazineSize(float fraction)
    {
        if (weapons == null || fraction <= 0f)
            return;

        foreach (Weapon weapon in weapons)
        {
            if (weapon?.Data == null)
                continue;

            int oldMaximum = weapon.Data.magSize;
            int newMaximum = Mathf.Max(oldMaximum + 1, Mathf.CeilToInt(oldMaximum * (1f + fraction)));
            weapon.Data.magSize = newMaximum;
        }
    }

    public void IncreaseAutomaticAmmoConservationChance(float amount)
    {
        if (amount > 0f)
            automaticAmmoConservationChance = Mathf.Clamp01(automaticAmmoConservationChance + amount);
    }

    // Kept for compatibility with older setup/code. This sets a minimum rather than adding.
    public void SetAutomaticAmmoConservationChance(float chance)
    {
        automaticAmmoConservationChance = Mathf.Clamp01(Mathf.Max(automaticAmmoConservationChance, chance));
    }

    public void IncreaseShotgunPierceTargets(int additionalTargets)
    {
        if (additionalTargets > 0)
            shotgunPierceTargets = Mathf.Max(1, shotgunPierceTargets + additionalTargets);
    }

    // Kept for compatibility with older setup/code.
    public void EnableShotgunPiercing(int totalTargets)
    {
        shotgunPierceTargets = Mathf.Max(shotgunPierceTargets, Mathf.Max(2, totalTargets));
    }

    public void IncreaseSniperPierceTargets(int additionalTargets)
    {
        if (additionalTargets > 0)
            sniperBonusPierceTargets += additionalTargets;
    }

    public void CaptureRunState(RunManager.PlayerShootState state)
    {
        if (state == null)
            return;

        EnsureUnlockArray();
        state.currentWeaponIndex = currentWeaponIndex;
        state.normalBulletDamage = normalBulletDamage;
        state.sniperBulletDamage = sniperBulletDamage;
        state.unlockedWeapons = unlockedWeapons != null ? (bool[])unlockedWeapons.Clone() : null;
        state.automaticAmmoConservationChance = automaticAmmoConservationChance;
        state.shotgunPierceTargets = shotgunPierceTargets;
        state.sniperBonusPierceTargets = sniperBonusPierceTargets;

        if (weapons == null)
        {
            state.weapons = null;
            return;
        }

        state.weapons = new RunManager.WeaponRuntimeState[weapons.Length];
        for (int i = 0; i < weapons.Length; i++)
        {
            WeaponData data = weapons[i]?.Data;
            RunManager.WeaponRuntimeState weaponState = new();
            state.weapons[i] = weaponState;

            if (data == null)
                continue;

            weaponState.fireRate = data.fireRate;
            weaponState.pelletsPerShot = data.pelletsPerShot;
            weaponState.spreadAngle = data.spreadAngle;
            weaponState.magSize = data.magSize;
            weaponState.reserveAmmo = data.reserveAmmo;
            weaponState.maxReserveAmmo = data.maxReserveAmmo;
            weaponState.reloadTime = data.reloadTime;
            weaponState.currentAmmo = data.currentAmmo;
        }
    }

    public void ApplyRunState(RunManager.PlayerShootState state)
    {
        if (state == null || weapons == null || weapons.Length == 0)
            return;

        normalBulletDamage = Mathf.Max(1, state.normalBulletDamage);
        sniperBulletDamage = Mathf.Max(1, state.sniperBulletDamage);
        automaticAmmoConservationChance = Mathf.Clamp01(state.automaticAmmoConservationChance);
        shotgunPierceTargets = Mathf.Max(1, state.shotgunPierceTargets);
        sniperBonusPierceTargets = Mathf.Max(0, state.sniperBonusPierceTargets);

        EnsureUnlockArray();
        if (state.unlockedWeapons != null)
        {
            for (int i = 0; i < unlockedWeapons.Length; i++)
                unlockedWeapons[i] = i < state.unlockedWeapons.Length && state.unlockedWeapons[i];
        }

        if (unlockedWeapons.Length > 0)
            unlockedWeapons[0] = true;

        if (state.weapons != null)
        {
            int count = Mathf.Min(weapons.Length, state.weapons.Length);
            for (int i = 0; i < count; i++)
            {
                WeaponData data = weapons[i]?.Data;
                RunManager.WeaponRuntimeState weaponState = state.weapons[i];
                if (data == null || weaponState == null)
                    continue;

                data.fireRate = Mathf.Max(0.01f, weaponState.fireRate);
                data.pelletsPerShot = Mathf.Max(1, weaponState.pelletsPerShot);
                data.spreadAngle = weaponState.spreadAngle;
                data.magSize = Mathf.Max(1, weaponState.magSize);
                data.maxReserveAmmo = Mathf.Max(0, weaponState.maxReserveAmmo);
                data.reserveAmmo = Mathf.Clamp(weaponState.reserveAmmo, 0, data.maxReserveAmmo);
                data.reloadTime = Mathf.Max(0.1f, weaponState.reloadTime);
                data.currentAmmo = Mathf.Clamp(weaponState.currentAmmo, 0, data.magSize);
            }
        }

        currentWeaponIndex = Mathf.Clamp(state.currentWeaponIndex, 0, weapons.Length - 1);
        if (!IsWeaponUnlocked(currentWeaponIndex))
            currentWeaponIndex = 0;

        isReloading = false;
        shootRequested = false;
        nextFireTime = 0f;

        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null)
                weapons[i].gameObject.SetActive(i == currentWeaponIndex && IsWeaponUnlocked(i));
        }
    }
}
