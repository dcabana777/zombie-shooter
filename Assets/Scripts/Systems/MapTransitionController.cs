using UnityEngine;

/// <summary>
/// Handles the end-of-map flow: stop spawning, offer a boss special upgrade,
/// then ask RunManager to preserve the player and load the next map.
/// </summary>
public class MapTransitionController : MonoBehaviour
{
    [SerializeField] private SpawnManager spawnManager;
    [SerializeField] private UpgradeMenuController upgradeMenuController;
    [SerializeField] private bool bossGrantsSpecialUpgrade = true;

    private bool transitionStarted;

    private void Awake()
    {
        if (spawnManager == null)
            spawnManager = FindAnyObjectByType<SpawnManager>();

        if (upgradeMenuController == null)
            upgradeMenuController = FindAnyObjectByType<UpgradeMenuController>();
    }

    private void OnEnable()
    {
        ZombieHealth.BossDied += HandleBossDied;
    }

    private void OnDisable()
    {
        ZombieHealth.BossDied -= HandleBossDied;
    }

    private void HandleBossDied(ZombieHealth boss)
    {
        if (transitionStarted)
            return;

        transitionStarted = true;
        spawnManager?.StopSpawning();

        if (bossGrantsSpecialUpgrade && upgradeMenuController != null)
        {
            upgradeMenuController.RequestBossSpecialUpgrade(TransitionToNextMap);
            return;
        }

        TransitionToNextMap();
    }

    private void TransitionToNextMap()
    {
        if (RunManager.Instance != null)
        {
            RunManager.Instance.TransitionToNextMap();
            return;
        }

        Debug.LogWarning("No RunManager exists, so the boss cannot transition to another map.", this);
    }
}
