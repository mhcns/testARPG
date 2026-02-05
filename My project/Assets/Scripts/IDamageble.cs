using UnityEngine;

public interface IDamageble
{
    void TakeDamage(Damage damage);
    bool isDead {get; }
}
