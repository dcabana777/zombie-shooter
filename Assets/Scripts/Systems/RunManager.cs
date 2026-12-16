using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Persists run state and controls map rotation across scene loads.
/// Put the same RunManager prefab in the title scene and each map scene.
/// The first instance survives; duplicates destroy themselves.
/// </summary>
public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    [Header("Map Scenes")]
    [Tooltip("Scene names for every playable map. They must also be in the Build Profile/Build Settings.")]
    [SerializeField] private string[] mapSceneNames = { "Gameplay", "Test Gameplay" };

    [Header("Debug")]
    [SerializeField] private bool logMapChoices = true;

    private readonly HashSet<string> firstCycleVisited = new();
    private bool runActive;
    private PlayerRunState savedPlayerState;
    private float runDifficultyElapsedTime;

    public bool RunActive => runActive;
    public float RunDifficultyElapsedTime => runDifficultyElapsedTime;
    public IReadOnlyCollection<string> FirstCycleVisited => firstCycleVisited;

    [Serializable]
    public class PlayerRunState
    {
        public PlayerHealthState health = new();
        public PlayerProgressionState progression = new();
        public PlayerMovementState movement = new();
        public PlayerShootState shooting = new();
    }

    [Serializable]
    public class PlayerHealthState
    {
        public int currentHealth;
        public int maximumHealth;
    }

    [Serializable]
    public class PlayerProgressionState
    {
        public int currentXP;
        public int totalXP;
        public int upgradeCount;
        public int pendingNormalChoices;
        public int pendingSpecialChoices;
        public List<SpecialUpgradeStackState> specialUpgradeStacks = new();
        public bool explosiveZombieDeaths;
        public float zombieExplosionRadius;
        public int zombieExplosionDamage;
    }


    [Serializable]
    public class SpecialUpgradeStackState
    {
        public string id;
        public int count;
    }

    [Serializable]
    public class PlayerMovementState
    {
        public float moveSpeed;
    }

    [Serializable]
    public class PlayerShootState
    {
        public int currentWeaponIndex;
        public int normalBulletDamage;
        public int sniperBulletDamage;
        public bool[] unlockedWeapons;
        public WeaponRuntimeState[] weapons;
        public float automaticAmmoConservationChance;
        public int shotgunPierceTargets;
        public int sniperBonusPierceTargets;
    }

    [Serializable]
    public class WeaponRuntimeState
    {
        public float fireRate;
        public int pelletsPerShot;
        public float spreadAngle;
        public int magSize;
        public int reserveAmmo;
        public int maxReserveAmmo;
        public float reloadTime;
        public int currentAmmo;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        if (Instance == this)
            SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDisable()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void Start()
    {
        // Useful when pressing Play directly inside a map scene during testing.
        string currentScene = SceneManager.GetActiveScene().name;
        if (!runActive && IsConfiguredMap(currentScene))
        {
            runActive = true;
            firstCycleVisited.Clear();
            firstCycleVisited.Add(currentScene);

            if (logMapChoices)
                Debug.Log($"RunManager started a test run from current map '{currentScene}'.", this);
        }
    }

    public void BeginNewRun()
    {
        List<string> maps = GetValidMaps();
        if (maps.Count == 0)
        {
            Debug.LogError("RunManager has no valid map scene names configured.", this);
            return;
        }

        runActive = true;
        savedPlayerState = null;
        runDifficultyElapsedTime = 0f;
        firstCycleVisited.Clear();

        string firstMap = maps[UnityEngine.Random.Range(0, maps.Count)];
        firstCycleVisited.Add(firstMap);

        if (logMapChoices)
            Debug.Log($"Starting new run on '{firstMap}'.", this);

        Time.timeScale = 1f;
        SceneManager.LoadScene(firstMap);
    }

    public void TransitionToNextMap()
    {
        if (!runActive)
        {
            string current = SceneManager.GetActiveScene().name;
            runActive = true;
            firstCycleVisited.Clear();
            if (IsConfiguredMap(current))
                firstCycleVisited.Add(current);
        }

        CaptureCurrentDifficultyState();
        CaptureCurrentPlayerState();

        List<string> maps = GetValidMaps();
        if (maps.Count == 0)
        {
            Debug.LogError("RunManager has no valid map scene names configured.", this);
            return;
        }

        string nextMap = ChooseNextMap(maps);
        if (string.IsNullOrEmpty(nextMap))
            return;

        if (logMapChoices)
            Debug.Log($"Transitioning to map '{nextMap}'.", this);

        Time.timeScale = 1f;
        SceneManager.LoadScene(nextMap);
    }

    public void EndRun()
    {
        runActive = false;
        savedPlayerState = null;
        runDifficultyElapsedTime = 0f;
        firstCycleVisited.Clear();
    }

    private string ChooseNextMap(List<string> maps)
    {
        if (firstCycleVisited.Count < maps.Count)
        {
            List<string> unvisited = new();
            foreach (string map in maps)
            {
                if (!firstCycleVisited.Contains(map))
                    unvisited.Add(map);
            }

            if (unvisited.Count > 0)
            {
                string chosen = unvisited[UnityEngine.Random.Range(0, unvisited.Count)];
                firstCycleVisited.Add(chosen);
                return chosen;
            }
        }

        // After every configured map has been visited once, there are no restrictions.
        return maps[UnityEngine.Random.Range(0, maps.Count)];
    }


    private void CaptureCurrentDifficultyState()
    {
        ZombieDifficultyManager difficulty = FindAnyObjectByType<ZombieDifficultyManager>();
        if (difficulty != null)
            runDifficultyElapsedTime = Mathf.Max(0f, difficulty.ElapsedTime);
    }

    private void CaptureCurrentPlayerState()
    {
        PlayerHealth health = FindAnyObjectByType<PlayerHealth>();
        if (health == null)
        {
            Debug.LogWarning("RunManager could not find a player to preserve before changing maps.", this);
            savedPlayerState = null;
            return;
        }

        GameObject player = health.gameObject;
        PlayerProgression progression = player.GetComponent<PlayerProgression>();
        PlayerController movement = player.GetComponent<PlayerController>();
        PlayerShoot shooting = player.GetComponent<PlayerShoot>();

        savedPlayerState = new PlayerRunState();
        health.CaptureRunState(savedPlayerState.health);
        progression?.CaptureRunState(savedPlayerState.progression);
        movement?.CaptureRunState(savedPlayerState.movement);
        shooting?.CaptureRunState(savedPlayerState.shooting);
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!runActive || savedPlayerState == null || !IsConfiguredMap(scene.name))
            return;

        StartCoroutine(ApplyStateAfterSceneStarts());
    }

    private IEnumerator ApplyStateAfterSceneStarts()
    {
        // Let the newly loaded Player's Awake/Start methods initialize their defaults first.
        yield return null;

        PlayerHealth health = FindAnyObjectByType<PlayerHealth>();
        if (health == null)
        {
            Debug.LogWarning("RunManager could not find PlayerHealth in the newly loaded map.", this);
            yield break;
        }

        GameObject player = health.gameObject;
        PlayerProgression progression = player.GetComponent<PlayerProgression>();
        PlayerController movement = player.GetComponent<PlayerController>();
        PlayerShoot shooting = player.GetComponent<PlayerShoot>();

        health.ApplyRunState(savedPlayerState.health);
        progression?.ApplyRunState(savedPlayerState.progression);
        movement?.ApplyRunState(savedPlayerState.movement);
        shooting?.ApplyRunState(savedPlayerState.shooting);
    }

    private bool IsConfiguredMap(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName) || mapSceneNames == null)
            return false;

        foreach (string map in mapSceneNames)
        {
            if (!string.IsNullOrWhiteSpace(map) && map == sceneName)
                return true;
        }

        return false;
    }

    private List<string> GetValidMaps()
    {
        List<string> maps = new();
        if (mapSceneNames == null)
            return maps;

        HashSet<string> seen = new();
        foreach (string map in mapSceneNames)
        {
            if (string.IsNullOrWhiteSpace(map) || !seen.Add(map))
                continue;

            maps.Add(map);
        }

        return maps;
    }
}
