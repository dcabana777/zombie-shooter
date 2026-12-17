using UnityEngine;

public class TitlePlayerDeathHandler : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerAim playerAim;

    private void Start()
    {
        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();

        if (playerController == null)
            playerController = GetComponent<PlayerController>();

        if (playerAim == null)
            playerAim = GetComponent<PlayerAim>();

        if (playerHealth != null)
            playerHealth.Died += HandleDeath;
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.Died -= HandleDeath;
    }

    private void HandleDeath()
    {
        if (playerController != null)
            playerController.enabled = false;

        if (playerAim != null)
            playerAim.enabled = false;
    }
}