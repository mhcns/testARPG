using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/CritChanceModifier")]
public class CritChanceModifierData : ModifierData
{
    public int critChanceIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        stats.RealStats.CritChance += critChanceIncrease;
    }
}
