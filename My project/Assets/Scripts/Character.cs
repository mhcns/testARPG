using UnityEngine;

public class Character : IDamageble
{
    public Health health { get;}
    public CharacterStats stats { get; }
    public bool isDead => health.currentHealth <= 0;

    public Character(Health health, CharacterStats stats)
    {
        this.health = health;
        this.stats = stats;

        this.health.OnDeath += Die;
    }

    void Die()
    {
        Debug.Log("Character has died.");
        // stop inputs, play death animation, etc.
    }

    public void TakeDamage(Damage damage)
    {
        int realDamageAmount = CalculateRealDamageAmount(damage);
        health.TakeDamage(realDamageAmount);
    }

    private int CalculateRealDamageAmount(Damage damage)
    {
        int realDamage = damage.Amount;
        bool negativeDamage = realDamage < 0;

        if (negativeDamage)
            realDamage = -realDamage;

        switch (damage.Type)
        {
            case DamageType.Physical:
                realDamage -= stats.Armor;
                break;
            case DamageType.Fire:
                realDamage -= stats.Resistences.fire;
                break;
            case DamageType.Cold:
                realDamage -= stats.Resistences.cold;
                break;
            case DamageType.Lightning:
                realDamage -= stats.Resistences.lightning;
                break;
            case DamageType.Chaos:
                realDamage -= stats.Resistences.chaos;
                break;
            case DamageType.True:
                // True damage ignores resistances
                break;
        }

        return negativeDamage? realDamage : Mathf.Max(realDamage, 0); // Ensure damage is not negative
    }
}
