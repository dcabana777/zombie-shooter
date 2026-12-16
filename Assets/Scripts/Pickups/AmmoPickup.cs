using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        // Make sure the pickup is not collected twice
        if (collected)
            return;

        // Check if the object is the player
        if (!other.CompareTag("Player"))
            return;

        // Access the player's shooting component
        PlayerShoot playerShoot = other.GetComponent<PlayerShoot>();

        if (playerShoot != null && playerShoot.AddAmmo())
        {
            collected = true;
            GameAudioController.PlayAmmoPickup();

            Destroy(gameObject);
        }
    }
}
