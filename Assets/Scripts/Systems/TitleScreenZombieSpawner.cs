using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleScreenZombieSpawner : MonoBehaviour
{
    [Header("Spawning")]
    [SerializeField] private GameObject[] zombiePrefabs;
    [SerializeField] private Transform[] spawnPoints;

    [Header("Population")]
    [SerializeField] private int initialZombieCount = 4;
    [SerializeField] private int maximumZombieCount = 18;
    [SerializeField] private float spawnInterval = 1f;

    [Header("Organization")]
    [SerializeField] private Transform zombieParent;

    private readonly List<GameObject> spawnedZombies = new();

    private IEnumerator Start()
    {
        for (int i = 0; i < initialZombieCount; i++)
        {
            SpawnZombie();
        }

        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            CleanupList();

            if (spawnedZombies.Count < maximumZombieCount)
            {
                SpawnZombie();
            }
        }
    }

    private void SpawnZombie()
    {
        if (zombiePrefabs == null || zombiePrefabs.Length == 0 ||
            spawnPoints == null || spawnPoints.Length == 0)
        {
            return;
        }

        GameObject prefab =
            zombiePrefabs[Random.Range(0, zombiePrefabs.Length)];

        Transform spawnPoint =
            spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject zombie = Instantiate(
            prefab,
            spawnPoint.position,
            spawnPoint.rotation,
            zombieParent
        );

        spawnedZombies.Add(zombie);
    }

    private void CleanupList()
    {
        spawnedZombies.RemoveAll(zombie => zombie == null);
    }
}