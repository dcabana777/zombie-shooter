using UnityEngine;

/// <summary>
/// Handles zombie health and damage from bullets.
/// Add this component to the zombie's main body/root object.
/// </summary>
public class ZombieHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maximumHealth = 100;
    [SerializeField] private int damagePerBullet = 25;

    [Header("Death")]
    [SerializeField] private float destroyDelay = 0f;

    private int currentHealth;
    private bool isDead;

    public int CurrentHealth => currentHealth;
    public int MaximumHealth => maximumHealth;

    private void Awake()
    {
        currentHealth = maximumHealth;
    }

    /// <summary>
    /// Allows other scripts, such as different weapon types, to deal damage directly.
    /// </summary>
    public void TakeDamage(int damageAmount)
    {
        if (isDead || damageAmount <= 0)
        {
            return;
        }

        currentHealth = Mathf.Max(currentHealth - damageAmount, 0);

        if (currentHealth == 0)
        {
            Die();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        HandleBulletHit(collision.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        HandleBulletHit(other.gameObject);
    }

    private void HandleBulletHit(GameObject otherObject)
    {
        if (!otherObject.CompareTag("Bullet"))
        {
            return;
        }

        TakeDamage(damagePerBullet);
        Destroy(otherObject);
    }

    private void Die()
    {
        isDead = true;

        // Disable the NavMeshAgent and colliders before destroying the zombie.
        UnityEngine.AI.NavMeshAgent agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null)
        {
            agent.enabled = false;
        }

        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider collider in colliders)
        {
            collider.enabled = false;
        }

        Destroy(gameObject, destroyDelay);
    }
}
