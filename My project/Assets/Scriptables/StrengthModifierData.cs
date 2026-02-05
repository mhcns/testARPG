using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/StrengthSourceModifier")]
public class StrengthModifierData : ModifierData
{
    public int strengthIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        stats.RealStats.Strength += strengthIncrease;
    }
}
