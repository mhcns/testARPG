using UnityEngine;

[CreateAssetMenu(menuName = "Character/Power Source")]
public class PowerSourceData : ScriptableObject
{
    public PowerSourceType powerType;
    public int maxPower;

    public PowerSource CreatePowerSource()
    {
        return new PowerSource(powerType, maxPower, maxPower);
    }
}

public class PowerSource
{
    public PowerSourceType Type;
    public int Current;
    public int Max;

    public PowerSource(PowerSourceType type, int current, int max)
    {
        Type = type;
        Current = current;
        Max = max;
    }

    // Method to be called whenever the character should regenerate power.
    public void PowerSourceRegen(int amount)
    {
        Current = Mathf.Min(Current + amount, Max);
    }
}

// Enum to define different types of power sources, if needed for future expansion.
public enum PowerSourceType
{
    // Exemples of different power sources. You can expand this as needed.
    Mana,
    Energy,
}
