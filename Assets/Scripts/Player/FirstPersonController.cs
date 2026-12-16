using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonController : MonoBehaviour
{
    public const string SensitivityPlayerPrefsKey = "LookSensitivityMultiplier";

    [SerializeField] private Transform firstPersonCameraPoint;

    // camera settings
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float adsSensitivity = 0.07f;
    [SerializeField] private float sensitivityMultiplier = 1f;

    // ADS settings
    [SerializeField] private float normalFOV = 80f;
    [SerializeField] private float adsFOV = 40f;
    [SerializeField] private float scopeFOV = 20f;
    [SerializeField] private float adsSpeed = 10f;

    [Header("weapon Positioning")]
    [SerializeField] private Transform weaponHolder;
    [SerializeField] private Transform firstPersonWeaponPoint;
    [SerializeField] private Transform rifleADSPoint;
    [SerializeField] private Transform shotgunADSPoint;
    [SerializeField] private Transform piercingADSPoint;

    [SerializeField] private Transform weaponSocket;

    private Vector3 originalWeaponPosition;
    private Quaternion originalWeaponRotation;

    private bool isFirstPerson = false;
    private float verticalRotation = 0f;

    private Camera mainCamera;
    private CameraFlow cameraFlow;
    private PlayerAim playerAim;
    [SerializeField] private GameObject playerModel;
    private Quaternion topDownRotation;
    private float topDownFOV;

    private PlayerShoot playerShoot;

    public bool IsFirstPerson => isFirstPerson;

    private void Start()
    {
        mainCamera = Camera.main;
        cameraFlow = mainCamera.GetComponent<CameraFlow>();
        playerAim = GetComponent<PlayerAim>();

        topDownRotation = mainCamera.transform.rotation;
        topDownFOV = mainCamera.fieldOfView;

        originalWeaponPosition = weaponHolder.localPosition;
        originalWeaponRotation = weaponHolder.localRotation;

        playerShoot = GetComponent<PlayerShoot>();
        sensitivityMultiplier = Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityPlayerPrefsKey, 1f), 0.25f, 2f);
    }

    public void SetSensitivityMultiplier(float value)
    {
        sensitivityMultiplier = Mathf.Clamp(value, 0.25f, 2f);
    }

    private void Update()
    {
        if (Keyboard.current == null || Mouse.current == null)
            return;

        if (Keyboard.current.vKey.wasPressedThisFrame)
        {
            ToggleView();
        }

        if (isFirstPerson)
        {
            HandleMouseLook();
            HandleADS();
        }
    }

    private void HandleMouseLook()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        bool isAiming = Mouse.current.rightButton.isPressed;

        float sensitivity = (isAiming ? adsSensitivity : mouseSensitivity) * sensitivityMultiplier;

        float mouseX = mouseDelta.x * sensitivity;
        float mouseY = mouseDelta.y * sensitivity;

        // horizontal rotation
        transform.Rotate(Vector3.up * mouseX);

        // vertical rotation
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -80f, 80f);    // mathf.clamp prevents player from rotating camera so far they become upside down


    }
    private Transform GetADSPoint()
    {
        switch (playerShoot.CurrentWeaponIndex)
        {
            case 0:
                return rifleADSPoint;

            case 1:
                return shotgunADSPoint;

            case 2:
                return piercingADSPoint;

            default:
                return rifleADSPoint;
        }
    }
    private void HandleADS()
    {
        bool isAiming = Mouse.current.rightButton.isPressed;

        float targetFOV = normalFOV;

        if (isAiming)
        {
            if (playerShoot.CurrentWeaponIndex == 2)
            {
                targetFOV = scopeFOV;
            }
            else
            {
                targetFOV = adsFOV;
            }
        }

        mainCamera.fieldOfView = Mathf.Lerp(
            mainCamera.fieldOfView,
            targetFOV,
            adsSpeed * Time.deltaTime
        );
    }

    private void LateUpdate()
    {
        if (!isFirstPerson)
        {
            if (weaponSocket != null)
            {
                weaponHolder.position = weaponSocket.position;
                weaponHolder.rotation = weaponSocket.rotation;
            }

            return;
        }


        // Update camera position and rotation
        mainCamera.transform.position = firstPersonCameraPoint.position;

        mainCamera.transform.rotation = firstPersonCameraPoint.rotation
            * Quaternion.Euler(verticalRotation, 0f, 0f);

        // Check if player is aiming
        bool isAiming = Mouse.current != null &&
            Mouse.current.rightButton.isPressed;

        // Select weapon position
        Transform targetPoint = isAiming
            ? GetADSPoint()
            : firstPersonWeaponPoint;

        // Smooth weapon movement relative to camera
        Vector3 targetPosition = mainCamera.transform.TransformPoint(
            targetPoint.localPosition);

        weaponHolder.position = Vector3.Lerp(
            weaponHolder.position,
            targetPosition,
            adsSpeed * Time.deltaTime
        );

        // Match weapon rotation to camera
        weaponHolder.rotation = mainCamera.transform.rotation
            * targetPoint.localRotation;
    }

    private void ToggleView()
    {
        isFirstPerson = !isFirstPerson;

        if (isFirstPerson)
        {

            // disables top down
            cameraFlow.enabled = false;
            playerAim.enabled = false;

            // hides players body
            playerModel.SetActive(false);



            // moves camera to first person
            verticalRotation = 0f;
            mainCamera.transform.position = firstPersonCameraPoint.position;
            mainCamera.transform.rotation = firstPersonCameraPoint.rotation;
            mainCamera.fieldOfView = normalFOV;

            // lock cursor
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            Debug.Log("First-person mode");

        }
        else
        {
            // restores top down
            cameraFlow.enabled = true;
            playerAim.enabled = true;

            // shows players body
            playerModel.SetActive(true);

            // Restore og weapon position and rotation
            weaponHolder.localPosition = originalWeaponPosition;
            weaponHolder.localRotation = originalWeaponRotation;

            // restores camera settings
            mainCamera.transform.rotation = topDownRotation;
            mainCamera.fieldOfView = topDownFOV;

            // unlocks cursor
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;


            Debug.Log("Top-down mode");

        }
    }
}
