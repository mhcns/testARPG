using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/FireResistanceModifier")]
public class FireResistanceModifierData : ModifierData
{
    public int fireResistanceIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        stats.RealStats.Resistances.Fire += fireResistanceIncrease;
    }
}
