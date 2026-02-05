using System;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStats
{
    public int Strength;
    public int Agility;
    public int Intelligence;
    public int Armor;
    public int Evasion;
    public float AttackSpeed;
    public int CurrentMana;
    public int ManaPool;
    public int CritChance;
    public int CritDamage;
    public Resistences Resistences;
    public List<Damage> AdditionalDamages;

    public CharacterStats(
        int strength,
        int agility,
        int intelligence,
        int armor,
        int evasion,
        float atkSpeed,
        int currentMana,
        int manaPool,
        List<Damage> additionalDamages,
        Resistences resistences
    )
    {
        Strength = strength;
        Agility = agility;
        Intelligence = intelligence;
        Armor = armor;
        Evasion = evasion;
        AttackSpeed = atkSpeed;
        CurrentMana = currentMana;
        ManaPool = manaPool;
        AdditionalDamages = additionalDamages;
        Resistences = new Resistences(
            resistences.fire,
            resistences.cold,
            resistences.lightning,
            resistences.chaos
        );
    }

    public void AddDamage(Damage damage)
    {
        AdditionalDamages.Add(damage);
    }
}

public struct Resistences
{
    public Resistences(int fire, int cold, int lightning, int chaos)
    {
        this.fire = fire;
        this.cold = cold;
        this.lightning = lightning;
        this.chaos = chaos;
    }
    
    public int fire;
    public int cold;
    public int lightning;
    public int chaos;
} 
