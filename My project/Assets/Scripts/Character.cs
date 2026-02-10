using UnityEngine;

[RequireComponent(typeof(CharacterStats))]
public class Character : IDamageble
{
    public CharacterStats Stats { get; }
    public Health Health => Stats.Health;
    public PowerSource PowerSource => Stats.PowerSource;
    public bool isDead => Health.Current <= 0;

    public Character(Health health, CharacterStats stats)
    {
        Stats = stats;
        Health.OnDeath += Die;
    }

    void Die()
    {
        Debug.Log("Character has died.");

        Health.OnDeath -= Die;

        // stop inputs, play death animation, etc.
    }

    public void TakeDamage(Damage damage)
    {
        int realDamageAmount = CalculateRealDamageAmount(damage);
        Health.TakeDamage(realDamageAmount);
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
                realDamage -= Stats.Armor;
                break;
            case DamageType.Fire:
                realDamage -= Stats.Resistances.Fire;
                break;
            case DamageType.Cold:
                realDamage -= Stats.Resistances.Cold;
                break;
            case DamageType.Lightning:
                realDamage -= Stats.Resistances.Lightning;
                break;
            case DamageType.Chaos:
                realDamage -= Stats.Resistances.Chaos;
                break;
            case DamageType.True:
                // True damage ignores resistances
                break;
        }

        return negativeDamage ? realDamage : Mathf.Max(realDamage, 0); // Ensure damage is not negative
    }
}
