using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maximumHealth = 100;

    private int currentHealth;
    private bool isDead;

    public int CurrentHealth => currentHealth;
    public int MaximumHealth => maximumHealth;
    public bool IsDead => isDead;
    public float NormalizedHealth => maximumHealth > 0 ? (float)currentHealth / maximumHealth : 0f;

    public event Action<int, int> HealthChanged;
    public event Action Died;

    private void Awake()
    {
        currentHealth = maximumHealth;
    }

    private void Start()
    {
        HealthChanged?.Invoke(currentHealth, maximumHealth);
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead || damageAmount <= 0)
            return;

        currentHealth = Mathf.Max(currentHealth - damageAmount, 0);
        HealthChanged?.Invoke(currentHealth, maximumHealth);

        if (currentHealth == 0)
            Die();
        else
            GameAudioController.PlayPlayerHurt();
    }

    public void Heal(int amount)
    {
        if (isDead || amount <= 0)
            return;

        currentHealth = Mathf.Min(currentHealth + amount, maximumHealth);
        HealthChanged?.Invoke(currentHealth, maximumHealth);
    }

    public void HealPercent(float fraction)
    {
        if (fraction <= 0f)
            return;

        Heal(Mathf.CeilToInt(maximumHealth * fraction));
    }

    public void IncreaseMaximumHealth(float fraction)
    {
        if (isDead || fraction <= 0f)
            return;

        int increase = Mathf.Max(1, Mathf.CeilToInt(maximumHealth * fraction));
        maximumHealth += increase;
        currentHealth += increase;
        HealthChanged?.Invoke(currentHealth, maximumHealth);
    }

    public void CaptureRunState(RunManager.PlayerHealthState state)
    {
        if (state == null)
            return;

        state.currentHealth = currentHealth;
        state.maximumHealth = maximumHealth;
    }

    public void ApplyRunState(RunManager.PlayerHealthState state)
    {
        if (state == null)
            return;

        maximumHealth = Mathf.Max(1, state.maximumHealth);
        currentHealth = Mathf.Clamp(state.currentHealth, 1, maximumHealth);
        isDead = false;
        HealthChanged?.Invoke(currentHealth, maximumHealth);
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        GameAudioController.PlayPlayerDeath();
        Died?.Invoke();
    }
}
