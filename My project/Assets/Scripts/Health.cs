using System;
using UnityEngine;

public class Health
{
    public int currentHealth;
    public int maxHealth;

    public Action OnDeath;

    public Health(int current, int max)
    {
        currentHealth = current;
        maxHealth = max;
    }

    public void TakeDamage(int damageAmount)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damageAmount;
        if(currentHealth <= 0)
        {
            OnDeath?.Invoke();
        }
    }
}
