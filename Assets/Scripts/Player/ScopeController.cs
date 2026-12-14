using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class ScopeController : MonoBehaviour
{
    private FirstPersonController firstPersonController;
    private PlayerShoot playerShoot;
    private GameMenuController gameMenuController;
    private UpgradeMenuController upgradeMenuController;

    private RawImage scopeImage;
    private Texture2D scopeTexture;

    [SerializeField] private GameObject piercingRifleModel;

    private void Start()
    {
        firstPersonController =
            GetComponentInParent<FirstPersonController>();

        playerShoot =
            GetComponentInParent<PlayerShoot>();

        gameMenuController = FindAnyObjectByType<GameMenuController>();
        upgradeMenuController = FindAnyObjectByType<UpgradeMenuController>();

        scopeImage = gameObject.AddComponent<RawImage>();
        scopeImage.raycastTarget = false;

        CreateScopeTexture();

        scopeImage.enabled = false;
    }

    private void CreateScopeTexture()
    {
        int width = 1920;
        int height = 1080;

        scopeTexture = new Texture2D(width, height);

        Color32[] pixels = new Color32[width * height];

        float radius = height * 0.45f;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float dx = x - width / 2f;
                float dy = y - height / 2f;

                float distance = Mathf.Sqrt(dx * dx + dy * dy);

                Color32 color = new Color32(0, 0, 0, 255);

                // Transparent circular viewing area
                if (distance < radius)
                {
                    color = new Color32(0, 0, 0, 0);

                    // Horizontal and vertical reticle
                    if (Mathf.Abs(dx) < 1.5f ||
                        Mathf.Abs(dy) < 1.5f)
                    {
                        color = new Color32(0, 0, 0, 255);
                    }
                }

                pixels[y * width + x] = color;
            }
        }

        scopeTexture.SetPixels32(pixels);
        scopeTexture.Apply();

        scopeImage.texture = scopeTexture;
    }

    private void Update()
    {
        if (firstPersonController == null ||
            playerShoot == null ||
            Mouse.current == null)
            return;

        bool menuOpen = gameMenuController != null &&
                        (gameMenuController.IsPaused || gameMenuController.IsGameOver);
        menuOpen = menuOpen || (upgradeMenuController != null && upgradeMenuController.IsOpen);

        bool isScoped =
            !menuOpen &&
            firstPersonController.IsFirstPerson &&
            playerShoot.CurrentWeaponIndex == 2 &&
            Mouse.current.rightButton.isPressed;

        scopeImage.enabled = isScoped;

        if (piercingRifleModel != null)
        {
            piercingRifleModel.SetActive(!isScoped);
        }
    }

    private void OnDestroy()
    {
        if (scopeTexture != null)
            Destroy(scopeTexture);
    }
}