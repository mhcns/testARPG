using System;
using System.Collections.Generic;
using UnityEngine;

public struct Resistances
{
    public Resistances(int fire, int cold, int lightning, int chaos)
    {
        this.Fire = fire;
        this.Cold = cold;
        this.Lightning = lightning;
        this.Chaos = chaos;
    }

    public int Fire;
    public int Cold;
    public int Lightning;
    public int Chaos;
}

public class CharacterStats
{
    [Header("Base Stats")]
    public int Strength;
    public int Dexterity;
    public int Intellect;

    [Space]
    [Header("Derived and Additional Stats")]
    public int Armor;
    public int Evasion;
    public float AttackSpeed;
    public Health Health;
    public PowerSource PowerSource;
    public int HealthRegen;
    public int PowerSourceRegen;
    public int CritChance;
    public int CritDamage;
    public int LifeSteal;
    public int ManaLeech;
    public List<Damage> AdditionalDamages;
    public Resistances Resistances;

    [NonSerialized]
    public CharacterStats RealStats;

    public CharacterStats(
        int strength,
        int dexterity,
        int intellect,
        int armor,
        int evasion,
        float atkSpeed,
        Health health,
        PowerSource powerSource,
        int healthRegen,
        int powerSourceRegen,
        int lifeSteal,
        int manaLeech,
        List<Damage> additionalDamages,
        Resistances resistences
    )
    {
        Strength = strength;
        Dexterity = dexterity;
        Intellect = intellect;
        Armor = armor;
        Evasion = evasion;
        AttackSpeed = atkSpeed;
        Health = health;
        PowerSource = powerSource;
        HealthRegen = healthRegen;
        PowerSourceRegen = powerSourceRegen;
        AdditionalDamages = additionalDamages;
        LifeSteal = lifeSteal;
        ManaLeech = manaLeech;
        Resistances = new Resistances(
            resistences.Fire,
            resistences.Cold,
            resistences.Lightning,
            resistences.Chaos
        );
        RealStats = new(
            Strength,
            Dexterity,
            Intellect,
            Armor,
            Evasion,
            AttackSpeed,
            Health,
            PowerSource,
            HealthRegen,
            PowerSourceRegen,
            LifeSteal,
            ManaLeech,
            AdditionalDamages,
            Resistances
        ); // Initially, RealStats is the same as base stats. It will be modified by modifiers.
    }

    public void AddDamage(Damage damage)
    {
        AdditionalDamages.Add(damage);
    }

    // Recalculate derived stats based on base stats and modifiers
    // This method should be called whenever base stats or modifiers change
    public void RecalculateStats()
    {
        ClearAdditionalStats();

        // This is where you would implement the logic to update Armor, Evasion, etc.
        //  based on Strength, Agility, Intelligence, and any active modifiers.
    }

    private void ClearAdditionalStats()
    {
        RealStats.Armor = Armor;
        RealStats.Evasion = Evasion;
        RealStats.AttackSpeed = AttackSpeed;
        RealStats.CritChance = CritChance;
        RealStats.CritDamage = CritDamage;
        RealStats.Health.Max = Health.Max;
        RealStats.PowerSource.Max = PowerSource.Max;
        RealStats.HealthRegen = HealthRegen;
        RealStats.PowerSourceRegen = PowerSourceRegen;
        RealStats.LifeSteal = LifeSteal;
        RealStats.ManaLeech = ManaLeech;
        RealStats.AdditionalDamages = new List<Damage>(AdditionalDamages);
        RealStats.Resistances = new Resistances(
            Resistances.Fire,
            Resistances.Cold,
            Resistances.Lightning,
            Resistances.Chaos
        );
    }
}
