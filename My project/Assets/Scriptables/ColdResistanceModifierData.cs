using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/ColdResistanceModifier")]
public class ColdResistanceModifierData : ModifierData
{
    public int coldResistanceIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        stats.RealStats.Resistances.Cold += coldResistanceIncrease;
    }
}
