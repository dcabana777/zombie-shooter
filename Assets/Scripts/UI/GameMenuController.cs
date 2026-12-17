using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameMenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Game Over UI")]
    [SerializeField] private TMP_Text finalScoreText;

    [Header("Scene Names")]
    [SerializeField] private string titleSceneName = "TitleScreen";

    [Header("Optional Explicit References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerProgression progression;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerAim playerAim;
    [SerializeField] private PlayerShoot playerShoot;
    [SerializeField] private FirstPersonController firstPersonController;
    [SerializeField] private UpgradeMenuController upgradeMenuController;
    [SerializeField] private OptionsMenuController optionsMenuController;

    private bool isPaused;
    private bool isGameOver;

    private bool playerControllerWasEnabled;
    private bool playerAimWasEnabled;
    private bool playerShootWasEnabled;
    private bool firstPersonWasEnabled;

    public bool IsPaused => isPaused;
    public bool IsGameOver => isGameOver;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void Start()
    {
        ResolvePlayerReferences();

        if (upgradeMenuController == null)
            upgradeMenuController = FindAnyObjectByType<UpgradeMenuController>();
        if (optionsMenuController == null)
            optionsMenuController = FindAnyObjectByType<OptionsMenuController>();

        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (playerHealth != null)
            playerHealth.Died += HandlePlayerDeath;
    }

    private void Update()
    {
        if (isGameOver || Keyboard.current == null)
            return;

        if (upgradeMenuController != null && upgradeMenuController.IsOpen)
            return;

        if (optionsMenuController != null && optionsMenuController.IsOpen)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
                optionsMenuController.CloseOptions();

            return;
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.Died -= HandlePlayerDeath;

        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        if (isPaused || isGameOver || (upgradeMenuController != null && upgradeMenuController.IsOpen))
            return;

        StoreAndDisablePlayerControls();
        isPaused = true;
        Time.timeScale = 0f;
        SetMenuCursor();
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (!isPaused || isGameOver)
            return;

        GameAudioController.PlayButtonClick();

        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
        RestorePlayerControls();
        RestoreGameplayCursor();
    }

    public void RestartGame()
    {
        GameAudioController.PlayButtonClick();
        Time.timeScale = 1f;

        if (RunManager.Instance != null)
            RunManager.Instance.BeginNewRun();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToTitle()
    {
        GameAudioController.PlayButtonClick();
        Time.timeScale = 1f;
        RunManager.Instance?.EndRun();
        SceneManager.LoadScene(titleSceneName);
    }

    public void QuitGame()
    {
        GameAudioController.PlayButtonClick();
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void HandlePlayerDeath()
    {
        if (isGameOver)
            return;

        if (pausePanel != null) pausePanel.SetActive(false);

        if (!isPaused)
            StoreAndDisablePlayerControls();

        isPaused = false;
        isGameOver = true;
        GameAudioController.PlayGameOver();
        Time.timeScale = 0f;
        SetMenuCursor();

        if (finalScoreText != null)
            finalScoreText.text = $"Score: {(progression != null ? progression.TotalXP : 0)}";

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    private void ResolvePlayerReferences()
    {
        if (playerHealth == null) playerHealth = FindAnyObjectByType<PlayerHealth>();
        if (progression == null) progression = FindAnyObjectByType<PlayerProgression>();
        if (playerHealth == null) return;

        GameObject player = playerHealth.gameObject;
        if (playerController == null) playerController = player.GetComponent<PlayerController>();
        if (playerAim == null) playerAim = player.GetComponent<PlayerAim>();
        if (playerShoot == null) playerShoot = player.GetComponent<PlayerShoot>();
        if (firstPersonController == null) firstPersonController = player.GetComponent<FirstPersonController>();
    }

    private void StoreAndDisablePlayerControls()
    {
        if (playerController != null) { playerControllerWasEnabled = playerController.enabled; playerController.enabled = false; }
        if (playerAim != null) { playerAimWasEnabled = playerAim.enabled; playerAim.enabled = false; }
        if (playerShoot != null) { playerShootWasEnabled = playerShoot.enabled; playerShoot.enabled = false; }
        if (firstPersonController != null) { firstPersonWasEnabled = firstPersonController.enabled; firstPersonController.enabled = false; }
    }

    private void RestorePlayerControls()
    {
        if (playerController != null) playerController.enabled = playerControllerWasEnabled;
        if (playerAim != null) playerAim.enabled = playerAimWasEnabled;
        if (playerShoot != null) playerShoot.enabled = playerShootWasEnabled;
        if (firstPersonController != null) firstPersonController.enabled = firstPersonWasEnabled;
    }

    private void SetMenuCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void RestoreGameplayCursor()
    {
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
}
