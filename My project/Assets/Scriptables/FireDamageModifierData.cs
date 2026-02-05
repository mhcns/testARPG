using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/Modifier/FireDamageModifier")]
public class FireDamageModifierData : ModifierData
{
    public float fireDamageIncrease;

    public override void ApplyModifier(CharacterStats stats)
    {
        foreach (Damage dmg in stats.RealStats.AdditionalDamages)
        {
            if (dmg.Type == DamageType.Fire)
            {
                dmg.Amount += (int)fireDamageIncrease;
            }
            else
            {
                stats.RealStats.AddDamage(new Damage((int)fireDamageIncrease, DamageType.Fire));
            }
        }
    }
}
