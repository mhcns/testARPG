using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/IntellectSourceModifier")]
public class IntellectModifierData : ModifierData
{
    public int intellectIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        stats.RealStats.Intellect += intellectIncrease;
    }
}
