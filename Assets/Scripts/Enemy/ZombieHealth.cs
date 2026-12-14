using System;
using UnityEngine;
using UnityEngine.AI;

public class ZombieHealth : MonoBehaviour
{
    [Header("Fallback Stats (overriden by ZombieStats when present")]
    [SerializeField] private int maximumHealth = 100;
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

    public event Action<ZombieHealth> Died;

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

    public void Configure(int newMaximumHealth, int newXPReward)
    {
        if (isDead)
            return;

        maximumHealth = Mathf.Max(1, newMaximumHealth);
        currentHealth = maximumHealth;
        xpReward = Mathf.Max(0, newXPReward);
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead || damageAmount <= 0)
            return;

        currentHealth = Mathf.Max(currentHealth - damageAmount, 0);

        if (currentHealth == 0)
            Die();
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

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

        foreach (Collider collider in GetComponentsInChildren<Collider>())
            collider.enabled = false;

        animatorBridge?.TriggerDeath();
        playerProgression?.AddXP(xpReward);
        lootDrop?.DropLoot();
        Died?.Invoke(this);

        Destroy(gameObject, Mathf.Max(0f, destroyDelay));
    }
}
