using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/ChaosResistanceModifier")]
public class ChaosResistanceModifierData : ModifierData
{
    public int chaosResistanceIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        stats.RealStats.Resistances.Chaos += chaosResistanceIncrease;
    }
}
