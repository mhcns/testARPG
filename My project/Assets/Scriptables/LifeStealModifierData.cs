using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/LifeStealModifier")]
public class LifeStealModifierData : ModifierData
{
    public int lifeStealIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        stats.RealStats.LifeSteal += lifeStealIncrease;
    }
}
