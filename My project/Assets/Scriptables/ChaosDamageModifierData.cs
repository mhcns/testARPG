using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/ChaosDamageModifier")]
public class ChaosDamageModifierData : ModifierData
{
    public float chaosDamageIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        foreach (Damage dmg in stats.RealStats.AdditionalDamages)
        {
            if (dmg.Type == DamageType.Chaos)
            {
                dmg.Amount += (int)chaosDamageIncrease;
            }
            else
            {
                stats.RealStats.AddDamage(new Damage((int)chaosDamageIncrease, DamageType.Chaos));
            }
        }
    }
}
