using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SpawnSelectionMode
{
    RoundRobin,
    Random
}

/// <summary>
/// Controls the timing and order of all child SpawnPoints.
/// Add this component to the parent object that contains the spawn points.
/// </summary>
public class SpawnManager : MonoBehaviour
{
    [Header("Spawn Setup")]
    [SerializeField] private GameObject zombiePrefab;
    [SerializeField] private Transform zombieParent;
    [SerializeField] private SpawnPoint[] spawnPoints;
    [SerializeField] private SpawnSelectionMode selectionMode = SpawnSelectionMode.RoundRobin;

    [Header("Spawn Flow")]
    [SerializeField] private bool spawnOnStart = true;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private int maxZombiesAlive = 5;
    [SerializeField] private int totalZombiesToSpawn = 0;

    private readonly List<GameObject> activeZombies = new();
    private int zombiesSpawned;
    private int nextSpawnIndex;
    private Coroutine spawnRoutine;

    public int ActiveZombieCount => activeZombies.Count;
    public bool IsSpawning { get; private set; }

    private void Awake()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            spawnPoints = GetComponentsInChildren<SpawnPoint>();
        }
    }

    private void Start()
    {
        if (spawnOnStart)
        {
            BeginSpawning();
        }
    }

    public void BeginSpawning()
    {
        if (IsSpawning)
        {
            return;
        }

        if (!ValidateSetup())
        {
            return;
        }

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

    public void SpawnOneZombie()
    {
        CleanupDestroyedZombies();

        if (activeZombies.Count >= maxZombiesAlive || !CanSpawnAnotherZombie())
        {
            return;
        }

        SpawnPoint spawnPoint = ChooseSpawnPoint();
        if (spawnPoint == null)
        {
            return;
        }

        Transform parent = zombieParent == null ? null : zombieParent;
        GameObject zombie = Instantiate(
            zombiePrefab,
            spawnPoint.GetSpawnPosition(),
            spawnPoint.transform.rotation,
            parent
        );

        activeZombies.Add(zombie);
        zombiesSpawned++;
    }

    private IEnumerator SpawnLoop()
    {
        while (IsSpawning)
        {
            SpawnOneZombie();

            if (!CanSpawnAnotherZombie())
            {
                StopSpawning();
                yield break;
            }

            yield return new WaitForSeconds(Mathf.Max(0.1f, spawnInterval));
        }
    }

    private SpawnPoint ChooseSpawnPoint()
    {
        List<SpawnPoint> availablePoints = new();

        foreach (SpawnPoint point in spawnPoints)
        {
            if (point != null && point.CanSpawn)
            {
                availablePoints.Add(point);
            }
        }

        if (availablePoints.Count == 0)
        {
            Debug.LogWarning("SpawnManager has no enabled SpawnPoints.", this);
            return null;
        }

        if (selectionMode == SpawnSelectionMode.Random)
        {
            return availablePoints[Random.Range(0, availablePoints.Count)];
        }

        SpawnPoint selectedPoint = availablePoints[nextSpawnIndex % availablePoints.Count];
        nextSpawnIndex++;
        return selectedPoint;
    }

    private bool CanSpawnAnotherZombie()
    {
        return totalZombiesToSpawn <= 0 || zombiesSpawned < totalZombiesToSpawn;
    }

    private void CleanupDestroyedZombies()
    {
        activeZombies.RemoveAll(zombie => zombie == null);
    }

    private bool ValidateSetup()
    {
        if (zombiePrefab == null)
        {
            Debug.LogError("SpawnManager needs a Zombie Prefab assigned.", this);
            return false;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("SpawnManager needs at least one SpawnPoint child.", this);
            return false;
        }

        if (maxZombiesAlive <= 0)
        {
            Debug.LogError("Max Zombies Alive must be greater than zero.", this);
            return false;
        }

        return true;
    }
}
