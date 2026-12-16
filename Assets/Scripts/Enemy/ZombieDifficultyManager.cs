using System;
using UnityEngine;

/// <summary>
/// Tracks run time and converts it into a simple difficulty stage.
/// Pausing the game with Time.timeScale = 0 automatically pauses this timer.
/// </summary>
public class ZombieDifficultyManager : MonoBehaviour
{
    [Header("Difficulty Timing")]
    [SerializeField, Min(1f)] private float secondsPerStage = 60f;

    [Header("Per-Stage Zombie Scaling")]
    [SerializeField, Min(0f)] private float healthIncreasePerStage = 0.12f;
    [SerializeField, Min(0f)] private float moveSpeedIncreasePerStage = 0.04f;
    [SerializeField, Min(0f)] private float damageIncreasePerStage = 0.10f;
    [SerializeField, Min(0f)] private float attackSpeedIncreasePerStage = 0.06f;

    [Header("Scaling Caps")]
    [SerializeField, Min(1f)] private float maximumMoveSpeedMultiplier = 1.75f;
    [SerializeField, Min(1f)] private float maximumAttackSpeedMultiplier = 2f;

    private float elapsedTime;
    private int currentStage;

    public float ElapsedTime => elapsedTime;
    public int CurrentStage => currentStage;
    public float SecondsPerStage => secondsPerStage;

    public event Action<int> DifficultyStageChanged;

    private void Awake()
    {
        if (RunManager.Instance != null && RunManager.Instance.RunActive)
            SetElapsedTime(RunManager.Instance.RunDifficultyElapsedTime, false);
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;

        int newStage = Mathf.Max(0, Mathf.FloorToInt(elapsedTime / secondsPerStage));
        if (newStage == currentStage)
            return;

        currentStage = newStage;
        DifficultyStageChanged?.Invoke(currentStage);
    }

    public void SetElapsedTime(float time, bool notifyStageChange = true)
    {
        int previousStage = currentStage;
        elapsedTime = Mathf.Max(0f, time);
        currentStage = Mathf.Max(0, Mathf.FloorToInt(elapsedTime / secondsPerStage));

        if (notifyStageChange && currentStage != previousStage)
            DifficultyStageChanged?.Invoke(currentStage);
    }

    public ZombieDifficultySnapshot GetSnapshot()
    {
        float healthMultiplier = 1f + currentStage * healthIncreasePerStage;
        float moveSpeedMultiplier = Mathf.Min(
            1f + currentStage * moveSpeedIncreasePerStage,
            maximumMoveSpeedMultiplier);
        float damageMultiplier = 1f + currentStage * damageIncreasePerStage;
        float attackSpeedMultiplier = Mathf.Min(
            1f + currentStage * attackSpeedIncreasePerStage,
            maximumAttackSpeedMultiplier);

        return new ZombieDifficultySnapshot(
            currentStage,
            healthMultiplier,
            moveSpeedMultiplier,
            damageMultiplier,
            attackSpeedMultiplier);
    }
}

public readonly struct ZombieDifficultySnapshot
{
    public static ZombieDifficultySnapshot Neutral =>
        new ZombieDifficultySnapshot(0, 1f, 1f, 1f, 1f);

    public int Stage { get; }
    public float HealthMultiplier { get; }
    public float MoveSpeedMultiplier { get; }
    public float DamageMultiplier { get; }
    public float AttackSpeedMultiplier { get; }

    public ZombieDifficultySnapshot(
        int stage,
        float healthMultiplier,
        float moveSpeedMultiplier,
        float damageMultiplier,
        float attackSpeedMultiplier)
    {
        Stage = stage;
        HealthMultiplier = healthMultiplier;
        MoveSpeedMultiplier = moveSpeedMultiplier;
        DamageMultiplier = damageMultiplier;
        AttackSpeedMultiplier = attackSpeedMultiplier;
    }
}
