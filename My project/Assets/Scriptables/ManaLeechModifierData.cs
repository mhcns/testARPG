using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/ManaLeechModifier")]
public class ManaLeechModifierData : ModifierData
{
    public int manaLeechIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        stats.RealStats.ManaLeech += manaLeechIncrease;
    }
}
