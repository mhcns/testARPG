using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/EvasionSourceModifier")]
public class EvasionModifierData : ModifierData
{
    public int evasionIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        stats.RealStats.Evasion += evasionIncrease;
    }
}
