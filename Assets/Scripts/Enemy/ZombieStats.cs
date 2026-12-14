using UnityEngine;
using UnityEngine.AI;

public enum ZombieSpawnRole
{
    Common,
    Heavy,
    Boss
}

/// <summary>
/// Defines the base statistics and spawn metadata for one zombie prefab.
/// The model is intentionally irrelevant to this component, so visuals can be
/// swapped later without changing gameplay behavior.
/// </summary>
public class ZombieStats : MonoBehaviour
{
    [Header("Identity / Spawning")]
    [SerializeField] private ZombieSpawnRole spawnRole = ZombieSpawnRole.Common;
    [SerializeField, Min(0)] private int minimumDifficultyStage = 0;
    [SerializeField, Min(0.01f)] private float spawnWeight = 1f;

    [Header("Base Combat Stats")]
    [SerializeField, Min(1)] private int maximumHealth = 100;
    [SerializeField, Min(0.1f)] private float moveSpeed = 3.5f;
    [SerializeField, Min(1)] private int attackDamage = 10;
    [SerializeField, Min(0.01f)] private float attackWindUp = 0.75f;
    [SerializeField, Min(0.01f)] private float attackCooldown = 1.5f;
    [SerializeField, Min(0.1f)] private float attackRange = 2f;

    [Header("Rewards")]
    [SerializeField, Min(0)] private int xpReward = 20;
    [SerializeField, Range(0f, 1f)] private float ammoDropChance = 0.2f;

    [Header("Difficulty")]
    [Tooltip("If disabled, this zombie always uses its base combat stats. Useful if a boss is balanced separately.")]
    [SerializeField] private bool affectedByDifficultyScaling = true;

    private ZombieHealth health;
    private ZombieMeleeAttack meleeAttack;
    private NavMeshAgent agent;
    private EnemyLootDrop lootDrop;
    private bool configured;

    public ZombieSpawnRole SpawnRole => spawnRole;
    public int MinimumDifficultyStage => minimumDifficultyStage;
    public float SpawnWeight => spawnWeight;
    public int XPReward => xpReward;

    private void Awake()
    {
        health = GetComponent<ZombieHealth>();
        meleeAttack = GetComponent<ZombieMeleeAttack>();
        agent = GetComponent<NavMeshAgent>();
        lootDrop = GetComponent<EnemyLootDrop>();
    }

    private void Start()
    {
        // Allows manually placed zombies to work even when they were not created by SpawnManager.
        if (!configured)
            ApplyDifficulty(ZombieDifficultySnapshot.Neutral);
    }

    public void ApplyDifficulty(ZombieDifficultySnapshot difficulty)
    {
        configured = true;

        float healthMultiplier = affectedByDifficultyScaling ? difficulty.HealthMultiplier : 1f;
        float speedMultiplier = affectedByDifficultyScaling ? difficulty.MoveSpeedMultiplier : 1f;
        float damageMultiplier = affectedByDifficultyScaling ? difficulty.DamageMultiplier : 1f;
        float attackSpeedMultiplier = affectedByDifficultyScaling ? difficulty.AttackSpeedMultiplier : 1f;

        int scaledHealth = Mathf.Max(1, Mathf.RoundToInt(maximumHealth * healthMultiplier));
        float scaledMoveSpeed = Mathf.Max(0.1f, moveSpeed * speedMultiplier);
        int scaledDamage = Mathf.Max(1, Mathf.RoundToInt(attackDamage * damageMultiplier));

        // A larger attack-speed multiplier means shorter wind-up and cooldown times.
        float scaledWindUp = Mathf.Max(0.05f, attackWindUp / attackSpeedMultiplier);
        float scaledCooldown = Mathf.Max(0.05f, attackCooldown / attackSpeedMultiplier);

        health?.Configure(scaledHealth, xpReward);
        meleeAttack?.Configure(scaledDamage, scaledWindUp, scaledCooldown, attackRange);

        if (agent != null)
            agent.speed = scaledMoveSpeed;

        lootDrop?.SetAmmoDropChance(ammoDropChance);
    }
}
