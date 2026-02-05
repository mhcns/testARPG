using UnityEngine;

public enum DamageType
{
    Physical,
    Fire,
    Cold,
    Lightning,
    Chaos,
    True
}
public class Damage
{
    public int Amount;
    public DamageType Type;

    public Damage(int amount, DamageType damageType)
    {
        Amount = amount;
        Type = damageType;
    }
}

public class DamageOverTime : Damage
{
    public int currentStacks;
    public int maxStacks;
    public float duration;
    public float tickInterval;

    public DamageOverTime(int amount, DamageType damageType, int currentStacks, int maxStacks, float duration, float tickInterval) 
        : base(amount, damageType)
    {
        this.currentStacks = currentStacks;
        this.maxStacks = maxStacks;
        this.duration = duration;
        this.tickInterval = tickInterval;
    }
}
