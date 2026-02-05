using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/LightningResistanceModifier")]
public class LightningResistanceModifierData : ModifierData
{
    public int lightningResistanceIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        stats.RealStats.Resistances.Lightning += lightningResistanceIncrease;
    }
}
