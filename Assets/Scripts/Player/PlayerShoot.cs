using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;


[DefaultExecutionOrder(100)]
public class PlayerShoot : MonoBehaviour
{

    //[SerializeField] private Transform firePoint;
    [SerializeField] private Weapon[] weapons;

    [SerializeField] private GameObject muzzleFlashPrefab;

    private int currentWeaponIndex = 0;
    private bool isReloading = false;
    private float nextFireTime = 0f;

    private bool shootRequested = false;

    private FirstPersonController firstPersonController;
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

    private void Start()
    {

        firstPersonController = GetComponent<FirstPersonController>();
        mainCamera = Camera.main;


        if (weapons == null || weapons.Length == 0)
            return;

        foreach (Weapon weapon in weapons)
        {
            if (weapon == null || weapon.Data == null || weapon.FirePoint == null)
            {
                Debug.LogError("Weapon configuration is incomplete.");
                enabled = false;
                return;
            }
        }

        for (int i = 0; i < weapons.Length; i++)
        {
            weapons[i].Data.currentAmmo = weapons[i].Data.magSize;

            // only display start weapon
            weapons[i].gameObject.SetActive(i == currentWeaponIndex);
        }
    }

    // Update is called once per frame
    private void Update()
    {
        if (Mouse.current == null || Keyboard.current == null)
            return;

        if (weapons == null || weapons.Length == 0)
            return;

        if (isReloading)
            return;

        // weapon switching
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            SwitchWeapon(0);

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            SwitchWeapon(1);

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            SwitchWeapon(2);

        // manual reload
        if (Keyboard.current.rKey.wasPressedThisFrame && currentWeapon.currentAmmo < currentWeapon.magSize && currentWeapon.reserveAmmo > 0)
        {
            StartCoroutine(Reload());
            return;
        }

        // shooting
        if (Mouse.current.leftButton.isPressed && Time.time >= nextFireTime && currentWeapon.currentAmmo > 0)
        {
            shootRequested = true;
        }
    }

    private void LateUpdate()
    {
        if (shootRequested)
        {
            Shoot();
            nextFireTime = Time.time + 1f / currentWeapon.fireRate;
            shootRequested = false;
        }
    }

    private void SwitchWeapon(int weaponIndex)
    {
        // makes sure weapons actually exist
        if (weaponIndex < 0 || weaponIndex >= weapons.Length)
            return;

        // if already equipped, no switching
        if (weaponIndex == currentWeaponIndex)
            return;

        // hides previous weapon
        currentWeaponObject.gameObject.SetActive(false);

        currentWeaponIndex = weaponIndex;

        // display new weapon
        currentWeaponObject.gameObject.SetActive(true);

        Debug.Log("Equipped: " + currentWeapon.weaponName);
        Debug.Log("Ammo: " + currentWeapon.currentAmmo + " / " + currentWeapon.reserveAmmo);
    }

    public bool AddAmmo()
    {
        // Check if reserve ammunition is already full
        if (currentWeapon.reserveAmmo >= currentWeapon.maxReserveAmmo)
        {
            Debug.Log("Reserve ammo is full!");
            return false;
        }

        // Calculate how much ammo the player can receive
        int ammoNeeded = currentWeapon.maxReserveAmmo
            - currentWeapon.reserveAmmo;

        int ammoAmount = Mathf.Min(currentWeapon.magSize, ammoNeeded);

        // Replenish reserve ammunition
        currentWeapon.reserveAmmo += ammoAmount;

        Debug.Log("Picked up " + ammoAmount + " ammo for "
            + currentWeapon.weaponName);

        Debug.Log("Reserve Ammo: " + currentWeapon.reserveAmmo
            + " / " + currentWeapon.maxReserveAmmo);

        return true;
    }

    private void Shoot()
    {
        // use equipped weapons firepoint
        Transform firePoint = currentWeaponObject.FirePoint;

        // spawns muzzle flash at tip of weapon
        if (muzzleFlashPrefab != null)
        {
            Instantiate(muzzleFlashPrefab, firePoint.position, firePoint.rotation);
        }

        Quaternion aimRotation = firePoint.rotation;

        // first person aiming
        if (firstPersonController != null && firstPersonController.IsFirstPerson && mainCamera != null)
        {
            Vector3 targetPoint = mainCamera.transform.position + mainCamera.transform.forward * 50f;

            Vector3 aimDirection = targetPoint - firePoint.position;

            aimRotation = Quaternion.LookRotation(aimDirection);
        }
        // top-down aiming
        else if (mainCamera != null && Mouse.current != null)
        {
            Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

            Plane aimPlane = new Plane(Vector3.up, firePoint.position);

            if (aimPlane.Raycast(ray, out float distance))
            {
                Vector3 targetPoint = ray.GetPoint(distance);

                Vector3 aimDirection = targetPoint - firePoint.position;

                aimDirection.y = 0f;

                if (aimDirection.sqrMagnitude > 0.0001f)
                {
                    aimRotation = Quaternion.LookRotation(aimDirection);
                }
            }
        }

        for (int i = 0; i < currentWeapon.pelletsPerShot; i++)
        {
            float angle = 0f;

            if (currentWeapon.pelletsPerShot > 1)
            {
                angle = -currentWeapon.spreadAngle / 2f + (currentWeapon.spreadAngle / (currentWeapon.pelletsPerShot - 1)) * i;
                // divides spread equally
            }

            Quaternion bulletRotation = aimRotation * Quaternion.Euler(0f, angle, 0f);   // rotates each bullet horizontally along y-axis

            Instantiate(currentWeapon.bulletPrefab, firePoint.position, bulletRotation);
        }

        currentWeapon.currentAmmo--;

        Debug.Log(currentWeapon.weaponName + " Ammo: " + currentWeapon.currentAmmo + " / " + currentWeapon.reserveAmmo);
    }

    private IEnumerator Reload()
    {
        isReloading = true;

        Debug.Log("Reloading " + currentWeapon.weaponName + "...");

        yield return new WaitForSeconds(currentWeapon.reloadTime);

        int ammoNeeded = currentWeapon.magSize - currentWeapon.currentAmmo;
        int ammoToReload = Mathf.Min(ammoNeeded, currentWeapon.reserveAmmo);


        currentWeapon.currentAmmo += ammoToReload;
        currentWeapon.reserveAmmo -= ammoToReload;

        isReloading = false;

        Debug.Log("Reload complete! " + currentWeapon.weaponName + " Ammo: " + currentWeapon.currentAmmo + " / " + currentWeapon.reserveAmmo);
    }


}
