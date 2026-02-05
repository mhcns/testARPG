using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/ChaosDamageModifier")]
public class ChaosDamageModifierData : ModifierData
{
    public float chaosDamageIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        foreach (Damage dmg in stats.AdditionalDamages)
        {
            if (dmg.Type == DamageType.Chaos)
            {
                dmg.Amount += (int)chaosDamageIncrease;
            }
            else
            {
                stats.AddDamage(new Damage((int)chaosDamageIncrease, DamageType.Chaos));
            }
        }
    }
}