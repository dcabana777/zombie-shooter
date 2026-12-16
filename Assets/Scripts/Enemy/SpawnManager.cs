using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

/// <summary>
/// Endless difficulty-driven zombie spawning.
/// Normal spawn cycles are either dispersed or grouped. Heavy spawns are an
/// additional roll at higher difficulty, and the boss is a one-time event.
/// </summary>
public class SpawnManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ZombieDifficultyManager difficultyManager;
    [SerializeField] private GameObject[] zombiePrefabs;
    [SerializeField] private Transform zombieParent;
    [SerializeField] private SpawnPoint[] spawnPoints;

    [Header("General Spawn Flow")]
    [SerializeField] private bool spawnOnStart = true;
    [SerializeField, Min(0.1f)] private float baseSpawnInterval = 3f;
    [SerializeField, Min(0.1f)] private float minimumSpawnInterval = 0.75f;
    [SerializeField, Min(0f)] private float spawnRateIncreasePerStage = 0.15f;
    [SerializeField, Min(1)] private int baseMaxZombiesAlive = 10;
    [SerializeField, Min(0)] private int maxAliveIncreasePerStage = 2;

    [Header("Dispersed Spawns")]
    [SerializeField, Min(1)] private int baseDispersedCount = 1;
    [SerializeField, Min(1)] private int extraDispersedZombieEveryStages = 3;
    [SerializeField, Min(0f)] private float dispersedDelayMin = 0.05f;
    [SerializeField, Min(0f)] private float dispersedDelayMax = 0.35f;

    [Header("Group Spawns")]
    [SerializeField, Min(0)] private int groupSpawnStartStage = 2;
    [SerializeField, Range(0f, 1f)] private float baseGroupChance = 0.20f;
    [SerializeField, Min(0f)] private float groupChanceIncreasePerStage = 0.08f;
    [SerializeField, Range(0f, 1f)] private float maximumGroupChance = 0.75f;
    [SerializeField, Min(1)] private int baseGroupSize = 3;
    [SerializeField, Min(1)] private int extraGroupZombieEveryStages = 2;
    [SerializeField, Min(0f)] private float groupSpawnDelay = 0.08f;
    [SerializeField, Min(0f)] private float groupScatterRadius = 1.5f;

    [Header("Multi-Point Group Spawns")]
    [SerializeField, Min(0)] private int multiGroupStartStage = 6;
    [SerializeField, Min(1)] private int extraGroupPointEveryStages = 3;
    [SerializeField, Min(1)] private int maximumGroupPoints = 3;

    [Header("Heavy Spawns")]
    [SerializeField, Min(0)] private int heavySpawnStartStage = 4;
    [SerializeField, Range(0f, 1f)] private float baseHeavyChance = 0.15f;
    [SerializeField, Min(0f)] private float heavyChanceIncreasePerStage = 0.05f;
    [SerializeField, Range(0f, 1f)] private float maximumHeavyChance = 0.50f;
    [SerializeField, Min(1)] private int extraHeavyZombieEveryStages = 4;
    [SerializeField, Min(0f)] private float heavySpawnDelay = 0.20f;

    [Header("Boss")]
    [FormerlySerializedAs("bossSpawnStage")]
    [Tooltip("How many additional global difficulty stages this map lasts before its boss appears. Difficulty itself persists across maps.")]
    [SerializeField, Min(0)] private int bossStagesAfterMapStart = 8;

    private readonly List<GameObject> activeZombies = new();
    private Coroutine spawnRoutine;
    private bool bossSpawned;
    private int mapStartStage;

    public int ActiveZombieCount
    {
        get
        {
            CleanupDestroyedZombies();
            return activeZombies.Count;
        }
    }

    public bool IsSpawning { get; private set; }
    public bool BossSpawned => bossSpawned;

    private void Awake()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
            spawnPoints = GetComponentsInChildren<SpawnPoint>();

        if (difficultyManager == null)
            difficultyManager = FindAnyObjectByType<ZombieDifficultyManager>();
    }

    private void Start()
    {
        mapStartStage = GetCurrentStage();

        if (spawnOnStart)
            BeginSpawning();
    }

    public void BeginSpawning()
    {
        if (IsSpawning || !ValidateSetup())
            return;

        IsSpawning = true;
        spawnRoutine = StartCoroutine(SpawnLoop());
    }

    public void StopSpawning()
    {
        IsSpawning = false;

        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }

    private IEnumerator SpawnLoop()
    {
        while (IsSpawning)
        {
            CleanupDestroyedZombies();

            int stage = GetCurrentStage();
            int maximumAlive = GetMaximumAlive(stage);

            if (activeZombies.Count < maximumAlive)
            {
                if (!bossSpawned && stage >= mapStartStage + bossStagesAfterMapStart)
                    TrySpawnBoss(stage, maximumAlive);

                if (activeZombies.Count < maximumAlive)
                {
                    bool useGroupSpawn = stage >= groupSpawnStartStage &&
                                         Random.value < GetGroupChance(stage);

                    if (useGroupSpawn)
                        yield return SpawnGroupEvent(stage, maximumAlive);
                    else
                        yield return SpawnDispersedEvent(stage, maximumAlive);
                }

                // Heavy spawns are additive: they can happen alongside the normal event.
                if (stage >= heavySpawnStartStage &&
                    activeZombies.Count < maximumAlive &&
                    Random.value < GetHeavyChance(stage))
                {
                    yield return SpawnHeavyEvent(stage, maximumAlive);
                }
            }

            yield return new WaitForSeconds(GetSpawnInterval(stage));
        }
    }

    private IEnumerator SpawnDispersedEvent(int stage, int maximumAlive)
    {
        int count = baseDispersedCount + stage / Mathf.Max(1, extraDispersedZombieEveryStages);

        for (int i = 0; i < count && activeZombies.Count < maximumAlive; i++)
        {
            SpawnPoint point = ChooseRandomSpawnPoint();
            GameObject prefab = ChooseZombiePrefab(ZombieSpawnRole.Common, stage);

            if (point != null && prefab != null)
                SpawnZombie(prefab, point, 0f);

            if (i < count - 1)
            {
                float delay = Random.Range(
                    Mathf.Min(dispersedDelayMin, dispersedDelayMax),
                    Mathf.Max(dispersedDelayMin, dispersedDelayMax));
                yield return new WaitForSeconds(delay);
            }
        }
    }

    private IEnumerator SpawnGroupEvent(int stage, int maximumAlive)
    {
        List<SpawnPoint> availablePoints = GetAvailableSpawnPoints();
        if (availablePoints.Count == 0)
            yield break;

        Shuffle(availablePoints);

        int pointCount = 1;
        if (stage >= multiGroupStartStage)
        {
            pointCount += (stage - multiGroupStartStage) /
                          Mathf.Max(1, extraGroupPointEveryStages) + 1;
        }

        pointCount = Mathf.Clamp(pointCount, 1,
            Mathf.Min(maximumGroupPoints, availablePoints.Count));

        int groupSize = baseGroupSize + stage / Mathf.Max(1, extraGroupZombieEveryStages);

        for (int pointIndex = 0;
             pointIndex < pointCount && activeZombies.Count < maximumAlive;
             pointIndex++)
        {
            SpawnPoint point = availablePoints[pointIndex];

            for (int i = 0; i < groupSize && activeZombies.Count < maximumAlive; i++)
            {
                GameObject prefab = ChooseZombiePrefab(ZombieSpawnRole.Common, stage);
                if (prefab != null)
                    SpawnZombie(prefab, point, groupScatterRadius);

                if (groupSpawnDelay > 0f)
                    yield return new WaitForSeconds(groupSpawnDelay);
            }
        }
    }

    private IEnumerator SpawnHeavyEvent(int stage, int maximumAlive)
    {
        int count = 1 + (stage - heavySpawnStartStage) /
                    Mathf.Max(1, extraHeavyZombieEveryStages);

        for (int i = 0; i < count && activeZombies.Count < maximumAlive; i++)
        {
            GameObject prefab = ChooseZombiePrefab(ZombieSpawnRole.Heavy, stage);
            SpawnPoint point = ChooseRandomSpawnPoint();

            if (prefab != null && point != null)
                SpawnZombie(prefab, point, groupScatterRadius * 0.5f);

            if (i < count - 1 && heavySpawnDelay > 0f)
                yield return new WaitForSeconds(heavySpawnDelay);
        }
    }

    private void TrySpawnBoss(int stage, int maximumAlive)
    {
        if (activeZombies.Count >= maximumAlive)
            return;

        GameObject bossPrefab = ChooseZombiePrefab(ZombieSpawnRole.Boss, stage);
        SpawnPoint point = ChooseRandomSpawnPoint();

        if (bossPrefab == null || point == null)
            return;

        if (SpawnZombie(bossPrefab, point, groupScatterRadius))
        {
            bossSpawned = true;
            GameAudioController.PlayBossMusic();
        }
    }

    private bool SpawnZombie(GameObject prefab, SpawnPoint point, float scatterRadius)
    {
        if (prefab == null || point == null)
            return false;

        Vector3 position = FindSpawnPosition(point.GetSpawnPosition(), scatterRadius);
        Transform parent = zombieParent == null ? null : zombieParent;

        GameObject zombie = Instantiate(prefab, position, point.transform.rotation, parent);

        ZombieStats stats = zombie.GetComponent<ZombieStats>();
        if (stats != null)
            stats.ApplyDifficulty(GetDifficultySnapshot());
        else
            Debug.LogWarning($"Spawned zombie prefab '{prefab.name}' has no ZombieStats component.", zombie);

        activeZombies.Add(zombie);
        return true;
    }

    private Vector3 FindSpawnPosition(Vector3 center, float scatterRadius)
    {
        if (scatterRadius <= 0f)
            return center;

        for (int i = 0; i < 8; i++)
        {
            Vector2 offset2D = Random.insideUnitCircle * scatterRadius;
            Vector3 candidate = center + new Vector3(offset2D.x, 0f, offset2D.y);

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                return hit.position;
        }

        return center;
    }

    private GameObject ChooseZombiePrefab(ZombieSpawnRole role, int stage)
    {
        if (zombiePrefabs == null || zombiePrefabs.Length == 0)
            return null;

        float totalWeight = 0f;
        List<GameObject> eligible = new();
        List<float> weights = new();

        foreach (GameObject prefab in zombiePrefabs)
        {
            if (prefab == null)
                continue;

            ZombieStats stats = prefab.GetComponent<ZombieStats>();
            if (stats == null || stats.SpawnRole != role || stage < stats.MinimumDifficultyStage)
                continue;

            float weight = Mathf.Max(0.01f, stats.SpawnWeight);
            eligible.Add(prefab);
            weights.Add(weight);
            totalWeight += weight;
        }

        if (eligible.Count == 0)
            return null;

        float roll = Random.value * totalWeight;
        float cumulative = 0f;

        for (int i = 0; i < eligible.Count; i++)
        {
            cumulative += weights[i];
            if (roll <= cumulative)
                return eligible[i];
        }

        return eligible[eligible.Count - 1];
    }

    private SpawnPoint ChooseRandomSpawnPoint()
    {
        List<SpawnPoint> available = GetAvailableSpawnPoints();
        return available.Count == 0 ? null : available[Random.Range(0, available.Count)];
    }

    private List<SpawnPoint> GetAvailableSpawnPoints()
    {
        List<SpawnPoint> available = new();

        if (spawnPoints == null)
            return available;

        foreach (SpawnPoint point in spawnPoints)
        {
            if (point != null && point.CanSpawn)
                available.Add(point);
        }

        return available;
    }

    private int GetCurrentStage()
    {
        return difficultyManager == null ? 0 : difficultyManager.CurrentStage;
    }

    private ZombieDifficultySnapshot GetDifficultySnapshot()
    {
        return difficultyManager == null
            ? ZombieDifficultySnapshot.Neutral
            : difficultyManager.GetSnapshot();
    }

    private float GetSpawnInterval(int stage)
    {
        float interval = baseSpawnInterval / (1f + stage * spawnRateIncreasePerStage);
        return Mathf.Max(minimumSpawnInterval, interval);
    }

    private int GetMaximumAlive(int stage)
    {
        return Mathf.Max(1, baseMaxZombiesAlive + stage * maxAliveIncreasePerStage);
    }

    private float GetGroupChance(int stage)
    {
        if (stage < groupSpawnStartStage)
            return 0f;

        int stagesSinceUnlock = stage - groupSpawnStartStage;
        return Mathf.Clamp01(Mathf.Min(
            maximumGroupChance,
            baseGroupChance + stagesSinceUnlock * groupChanceIncreasePerStage));
    }

    private float GetHeavyChance(int stage)
    {
        if (stage < heavySpawnStartStage)
            return 0f;

        int stagesSinceUnlock = stage - heavySpawnStartStage;
        return Mathf.Clamp01(Mathf.Min(
            maximumHeavyChance,
            baseHeavyChance + stagesSinceUnlock * heavyChanceIncreasePerStage));
    }

    private void CleanupDestroyedZombies()
    {
        activeZombies.RemoveAll(zombie => zombie == null);
    }

    private bool ValidateSetup()
    {
        if (zombiePrefabs == null || zombiePrefabs.Length == 0)
        {
            Debug.LogError("SpawnManager needs at least one zombie prefab assigned.", this);
            return false;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("SpawnManager needs at least one SpawnPoint.", this);
            return false;
        }

        if (difficultyManager == null)
            Debug.LogWarning("SpawnManager has no ZombieDifficultyManager. Zombies will remain at difficulty stage 0.", this);

        return true;
    }

    private static void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
