using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Handles zombie health and damage from bullets.
/// Add this component to the zombie's ROOT object, not any visual child
/// </summary>
public class ZombieHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maximumHealth = 100;

    [Header("XP Reward")]
    [SerializeField] private int xpReward = 20;

    [Header("Death")]
    [SerializeField] private float destroyDelay = 1.5f;

    private int currentHealth;
    private bool isDead;

    private NavMeshAgent agent;
    private EnemyPathfinding pathfinding;
    private ZombieMeleeAttack meleeAttack;
    private ZombieAnimatorBridge animatorBridge;
    private EnemyLootDrop lootDrop;

    private PlayerProgression playerProgression;

    public int CurrentHealth => currentHealth;
    public int MaximumHealth => maximumHealth;
    public bool IsDead => isDead;

    private void Awake()
    {
        currentHealth = maximumHealth;

        agent = GetComponent<NavMeshAgent>();
        pathfinding = GetComponent<EnemyPathfinding>();
        meleeAttack = GetComponent<ZombieMeleeAttack>();
        animatorBridge = GetComponent<ZombieAnimatorBridge>();
        lootDrop = GetComponent<EnemyLootDrop>();

        playerProgression = FindAnyObjectByType<PlayerProgression>();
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

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    //private void OnCollisionEnter(Collision collision)
    //{
    //    HandleBulletHit(collision.gameObject);
    //}

    //private void OnTriggerEnter(Collider other)
    //{
    //    HandleBulletHit(other.gameObject);
    //}

    //private void HandleBulletHit(GameObject otherObject)
    //{
    //    if (!otherObject.CompareTag("Bullet"))
    //    {
    //        return;
    //    }

    //    TakeDamage(damagePerBullet);
    //    Destroy(otherObject);
    //}

    private void Die()
    {
        if (isDead)
            return;
        
        isDead = true;

        // Disable the NavMeshAgent and colliders before destroying the zombie.
        if (pathfinding != null)
            pathfinding.enabled = false;

        if (meleeAttack != null)
            meleeAttack.enabled = false;

        if (agent != null && agent.enabled)
        {
            if (agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }

            agent.enabled = false;
        }

        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider collider in colliders)
        {
            collider.enabled = false;
        }

        if (animatorBridge != null)
            animatorBridge.TriggerDeath();

        if (playerProgression != null)
            playerProgression.AddXP(xpReward);

        if (lootDrop != null)
            lootDrop.DropLoot();

        Destroy(gameObject, Mathf.Max(0f, destroyDelay));
    }
}
