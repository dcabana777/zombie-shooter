using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonController : MonoBehaviour
{
    [SerializeField] private Transform firstPersonCameraPoint;

    // camera settings
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float adsSensitivity = 0.07f;

    // ADS settings
    [SerializeField] private float normalFOV = 80f;
    [SerializeField] private float adsFOV = 40f;
    [SerializeField] private float adsSpeed = 10f;

    private bool isFirstPerson = false;
    private float verticalRotation = 0f;

    private Camera mainCamera;
    private CameraFlow cameraFlow;
    private PlayerAim playerAim;
    private MeshRenderer playerRenderer;
    private Quaternion topDownRotation;
    private float topDownFOV;

    public bool IsFirstPerson => isFirstPerson;

    private void Start()
    {
        mainCamera = Camera.main;
        cameraFlow = mainCamera.GetComponent<CameraFlow>();
        playerAim = GetComponent<PlayerAim>();
        playerRenderer = GetComponent<MeshRenderer>();

        topDownRotation = mainCamera.transform.rotation;
        topDownFOV = mainCamera.fieldOfView;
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

        float sensitivity = isAiming ? adsSensitivity : mouseSensitivity;

        float mouseX = mouseDelta.x * mouseSensitivity;
        float mouseY = mouseDelta.y * mouseSensitivity;

        // horizontal rotation
        transform.Rotate(Vector3.up * mouseX);

        // vertical rotation
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -80f, 80f);    // mathf.clamp prevents player from rotating camera so far they become upside down


    }

    private void HandleADS()
    {
        bool isAiming = Mouse.current.rightButton.isPressed;

        float targetFOV = isAiming ? adsFOV : normalFOV;

        // math.lerp allows smooth transition for ads
        mainCamera.fieldOfView = Mathf.Lerp(mainCamera.fieldOfView, targetFOV, adsSpeed * Time.deltaTime);

    }

    private void LateUpdate()
    {
        if (!isFirstPerson)
            return;

        mainCamera.transform.position = firstPersonCameraPoint.position;

        mainCamera.transform.rotation = firstPersonCameraPoint.rotation * Quaternion.Euler(verticalRotation, 0f, 0f);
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
            playerRenderer.enabled = false;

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
            playerRenderer.enabled = true;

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
