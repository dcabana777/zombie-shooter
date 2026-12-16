using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class ZombieHealth : MonoBehaviour
{
    [Header("Fallback Stats (overridden by ZombieStats when present)")]
    [SerializeField] private int maximumHealth = 100;
    [SerializeField] private int xpReward = 20;

    [Header("Death")]
    [SerializeField] private float destroyDelay = 1.5f;

    [Header("Special Death VFX")]
    [Tooltip("Optional particle prefab spawned when Volatile Corpses triggers on this zombie.")]
    [SerializeField] private GameObject deathExplosionEffectPrefab;
    [SerializeField] private Vector3 deathExplosionEffectOffset = new Vector3(0f, 1f, 0f);
    [SerializeField, Min(0.01f)] private float deathExplosionEffectScale = 1f;

    private int currentHealth;
    private bool isDead;

    private NavMeshAgent agent;
    private EnemyPathfinding pathfinding;
    private ZombieMeleeAttack meleeAttack;
    private ZombieAnimatorBridge animatorBridge;
    private ZombieAudio zombieAudio;
    private EnemyLootDrop lootDrop;
    private ZombieStats zombieStats;
    private PlayerProgression playerProgression;

    public int CurrentHealth => currentHealth;
    public int MaximumHealth => maximumHealth;
    public bool IsDead => isDead;

    public event Action<ZombieHealth> Died;
    public static event Action<ZombieHealth> BossDied;

    private void Awake()
    {
        currentHealth = maximumHealth;
        agent = GetComponent<NavMeshAgent>();
        pathfinding = GetComponent<EnemyPathfinding>();
        meleeAttack = GetComponent<ZombieMeleeAttack>();
        animatorBridge = GetComponent<ZombieAnimatorBridge>();
        zombieAudio = GetComponentInChildren<ZombieAudio>(true);
        lootDrop = GetComponent<EnemyLootDrop>();
        zombieStats = GetComponent<ZombieStats>();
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
        else
            zombieAudio?.PlayHurt();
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

        TriggerDeathExplosionIfEnabled();

        Died?.Invoke(this);

        if (zombieStats != null && zombieStats.SpawnRole == ZombieSpawnRole.Boss)
            BossDied?.Invoke(this);

        Destroy(gameObject, Mathf.Max(0f, destroyDelay));
    }

    private void TriggerDeathExplosionIfEnabled()
    {
        if (playerProgression == null || !playerProgression.ExplosiveZombieDeaths)
            return;

        float radius = playerProgression.ZombieExplosionRadius;
        int damage = playerProgression.ZombieExplosionDamage;

        if (deathExplosionEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                deathExplosionEffectPrefab,
                transform.position + deathExplosionEffectOffset,
                Quaternion.identity);
            effect.transform.localScale *= Mathf.Max(0.01f, deathExplosionEffectScale);
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, radius);
        HashSet<ZombieHealth> damaged = new();

        foreach (Collider hit in hits)
        {
            ZombieHealth other = hit.GetComponentInParent<ZombieHealth>();
            if (other == null || other == this || other.IsDead || !damaged.Add(other))
                continue;

            other.TakeDamage(damage);
        }
    }
}
