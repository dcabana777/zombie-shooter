using System;
using UnityEngine;

/// <summary>
/// Basic player health. ZombieMeleeAttack already calls TakeDamage(int), so adding this
/// component to the Player root makes existing zombie attacks functional.
/// </summary>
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

        Debug.Log($"Player took {damageAmount} damage. Health: {currentHealth}/{maximumHealth}", this);

        if (currentHealth == 0)
            Die();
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

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        Debug.Log("Player died.", this);
        Died?.Invoke();
    }
}
