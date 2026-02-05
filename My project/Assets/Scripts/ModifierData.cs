using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/ModifierData")]
public abstract class ModifierData : ScriptableObject
{
    public abstract void ApplyModifier(CharacterStats stats);
}

public class Modifier
{
    public ModifierData Data { get; }
    public float Value { get; }

    public Modifier(ModifierData data, float value)
    {
        Data = data;
        Value = value;
    }

    public void Apply(CharacterStats stats)
    {
        Data.ApplyModifier(stats);
    }
}

public enum ModifierType
{
    AddFireDmg,
    AddColdDmg,
    AddLightningDmg,
    AddChaosDmg,
    IncreaseCritChance,
    IncreaseCritDamage,
    IncreaseAttackSpeed,
    IncreaseHealth,
    IncreaseManaPool,
    IncreaseArmor,
    IncreaseEvasion,
    IncreaseStrength,
    IncreaseAgility,
    IncreaseIntelligence,
    IncreaseFireResist,
    IncreaseColdResist,
    IncreaseLightningResist,
    IncreaseChaosResist,
    IncreaseHealthRegen,
    IncreaseManaRegen,
    AddLifeSteal,
    AddManaSteal,
}
