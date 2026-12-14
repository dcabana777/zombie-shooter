using UnityEngine;


public class EnemyLootDrop : MonoBehaviour
{
    [SerializeField] private GameObject ammoPickupPrefab;

    [SerializeField, Range(0f, 1f)]
    private float ammoDropChance = 0.2f;

    [SerializeField] private float dropHeight = 0.5f;

    private bool hasDroppedLoot = false;

    public void SetAmmoDropChance(float chance)
    {
        ammoDropChance = Mathf.Clamp01(chance);
    }

    public void DropLoot()
    {
        // Prevent duplicate loot drops
        if (hasDroppedLoot)
            return;

        hasDroppedLoot = true;

        if (ammoPickupPrefab == null)
            return;

        // Roll for a random ammo drop
        if (Random.value < ammoDropChance)
        {
            Vector3 spawnPosition = transform.position
                + Vector3.up * dropHeight;

            Instantiate(ammoPickupPrefab,
                spawnPosition, Quaternion.identity);

            Debug.Log("Zombie dropped ammo!");
        }
    }
}
