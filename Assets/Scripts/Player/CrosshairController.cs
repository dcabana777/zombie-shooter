using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class CrosshairController : MonoBehaviour
{
    [SerializeField] private float lineLength = 12f;
    [SerializeField] private float lineThickness = 2f;
    [SerializeField] private float smoothSpeed = 15f;

    private FirstPersonController firstPersonController;
    private PlayerShoot playerShoot;
<<<<<<< Updated upstream
=======
    private GameMenuController gameMenuController;
    private UpgradeMenuController upgradeMenuController;
>>>>>>> Stashed changes

    private RectTransform crosshairRoot;
    private RectTransform top;
    private RectTransform bottom;
    private RectTransform left;
    private RectTransform right;
    private RectTransform centerDot;

    private float currentGap = 10f;

    private void Start()
    {
        firstPersonController = GetComponentInParent<FirstPersonController>();
        playerShoot = GetComponentInParent<PlayerShoot>();
<<<<<<< Updated upstream
=======
        gameMenuController = FindAnyObjectByType<GameMenuController>();
        upgradeMenuController = FindAnyObjectByType<UpgradeMenuController>();
>>>>>>> Stashed changes

        // Create crosshair container
        GameObject root = new GameObject("Crosshair", typeof(RectTransform));

        root.transform.SetParent(transform, false);

        crosshairRoot = root.GetComponent<RectTransform>();
        crosshairRoot.anchorMin = new Vector2(0.5f, 0.5f);
        crosshairRoot.anchorMax = new Vector2(0.5f, 0.5f);
        crosshairRoot.anchoredPosition = Vector2.zero;
        crosshairRoot.sizeDelta = Vector2.zero;

        // Create crosshair pieces
        top = CreatePiece("Top", lineThickness, lineLength);
        bottom = CreatePiece("Bottom", lineThickness, lineLength);
        left = CreatePiece("Left", lineLength, lineThickness);
        right = CreatePiece("Right", lineLength, lineThickness);
        centerDot = CreatePiece("CenterDot", 4f, 4f);

        root.SetActive(false);
    }

    private RectTransform CreatePiece(string pieceName, float width, float height)
    {
        GameObject piece = new GameObject(pieceName, typeof(RectTransform));

        piece.transform.SetParent(crosshairRoot, false);

        Image image = piece.AddComponent<Image>();
        image.color = Color.white;
        image.raycastTarget = false;

        Outline outline = piece.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(1f, -1f);

        RectTransform rect = piece.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(width, height);

        return rect;
    }

    private void Update()
    {
        if (firstPersonController == null || playerShoot == null)
            return;

        bool isFirstPerson = firstPersonController.IsFirstPerson;

<<<<<<< Updated upstream
=======
        // check if menu open
        bool menuOpen = gameMenuController != null && (gameMenuController.IsPaused || gameMenuController.IsGameOver);
        menuOpen = menuOpen || (upgradeMenuController != null && upgradeMenuController.IsOpen);

>>>>>>> Stashed changes
        // Check if the player is aiming down sights
        bool isAiming = Mouse.current != null &&
                        Mouse.current.rightButton.isPressed;

        // Only show crosshair in first-person mode when not aiming
        bool showCrosshair = isFirstPerson && !isAiming;

        crosshairRoot.gameObject.SetActive(showCrosshair);

        if (!showCrosshair)
            return;

        int weaponIndex = playerShoot.CurrentWeaponIndex;

        float activeLength = weaponIndex == 1 ? 16f : lineLength;
        float activeThickness = weaponIndex == 1 ? 4f : lineThickness;

        top.sizeDelta = new Vector2(activeThickness, activeLength);
        bottom.sizeDelta = new Vector2(activeThickness, activeLength);
        left.sizeDelta = new Vector2(activeLength, activeThickness);
        right.sizeDelta = new Vector2(activeLength, activeThickness);

        float targetGap = 10f;

        // Weapon-specific crosshair styles
        switch (weaponIndex)
        {
            case 0: // Automatic Rifle
                top.gameObject.SetActive(true);
                centerDot.gameObject.SetActive(false);
                targetGap = 10f;
                break;

            case 1: // Shotgun
                top.gameObject.SetActive(false);
                centerDot.gameObject.SetActive(true);
                targetGap = 18f;
                break;

            case 2: // Piercing Rifle
                top.gameObject.SetActive(true);
                centerDot.gameObject.SetActive(true);
                targetGap = 7f;
                break;
        }

        // Expand while moving
        if (Keyboard.current != null)
        {
            bool isMoving =
                Keyboard.current.wKey.isPressed ||
                Keyboard.current.aKey.isPressed ||
                Keyboard.current.sKey.isPressed ||
                Keyboard.current.dKey.isPressed;

            if (isMoving)
                targetGap += 6f;
        }

        if (Mouse.current != null)
        {
            // Expand while holding fire
            if (Mouse.current.leftButton.isPressed)
                targetGap += 10f;


        }

        currentGap = Mathf.Lerp(
            currentGap,
            targetGap,
            smoothSpeed * Time.deltaTime
        );

        UpdatePositions(activeLength);
    }

    private void UpdatePositions(float activeLength)
    {
        float distance = currentGap + activeLength / 2f;

        top.anchoredPosition = new Vector2(0f, distance);
        bottom.anchoredPosition = new Vector2(0f, -distance);
        left.anchoredPosition = new Vector2(-distance, 0f);
        right.anchoredPosition = new Vector2(distance, 0f);

        centerDot.anchoredPosition = Vector2.zero;
    }
}