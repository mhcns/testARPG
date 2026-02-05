using System;
using UnityEngine;

public class Health
{
    public int Current;
    public int Max;

    public Action OnDeath;

    public Health(int current, int max)
    {
        Current = current;
        Max = max;
    }

    public void ModifyMaxHealth(int amount)
    {
        Max += amount;
        Current = Mathf.Min(Current, Max);
    }

    public void TakeDamage(int damageAmount)
    {
        if (Current <= 0)
            return;

        Current -= damageAmount;
        if (Current <= 0)
        {
            OnDeath?.Invoke();
        }
    }
}
