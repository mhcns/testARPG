using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerTestController : MonoBehaviour
{
    public InputActionAsset input;
    private Rigidbody2D rb;
    public float force = 10f;

    [Header("Character Stats")]
    public int Strength = 10;
    public int Dexterity = 10;
    public int Intellect = 10;
    public int Armor = 5;
    public int Evasion = 5;
    public float AttackSpeed = 1f;
    public float MoveSpeed = 10f;
    public int MaxHealth = 100;
    public PowerSourceType PowerSourceType = PowerSourceType.Mana;
    public int MaxPowerSource = 50;
    public int HealthRegen = 0;
    public int PowerSourceRegen = 0;
    public int CritChance = 1;
    public int CritDamage = 1;
    public int LifeSteal = 0;
    public int ManaLeech = 0;
    public List<Damage> AdditionalDamages;
    public int FireResist = 0;
    public int ColdResist = 0;
    public int LightningResist = 0;
    public int ChaosResist = 0;

    private Character character;
    private Vector2 moveInput;

    void Awake()
    {
        moveInput = Vector2.zero;
        rb = GetComponent<Rigidbody2D>();
        character = new Character(
            new Health(MaxHealth, MaxHealth),
            new CharacterStats(
                Strength,
                Dexterity,
                Intellect,
                Armor,
                Evasion,
                AttackSpeed,
                MoveSpeed,
                new Health(MaxHealth, MaxHealth),
                new PowerSource(PowerSourceType, MaxPowerSource, MaxPowerSource),
                CritChance,
                CritDamage,
                LifeSteal,
                ManaLeech,
                AdditionalDamages,
                new Resistances(FireResist, ColdResist, LightningResist, ChaosResist)
            )
        );
    }

    void Update()
    {
        Move();
    }

    #region ------------------- MOVEMENT ------------------------
    public void Move()
    {
        moveInput = Vector2.zero;

#if !ENABLE_INPUT_SYSTEM
        switch (
            Input.GetKey(KeyCode.W) ? KeyCode.W
            : Input.GetKey(KeyCode.S) ? KeyCode.S
            : Input.GetKey(KeyCode.A) ? KeyCode.A
            : Input.GetKey(KeyCode.D) ? KeyCode.D
            : KeyCode.None
        )
        {
            case KeyCode.W:
                moveInput = Vector2.up;
                break;
            case KeyCode.S:
                moveInput = Vector2.down;
                break;
            case KeyCode.A:
                moveInput = Vector2.left;
                break;
            case KeyCode.D:
                moveInput = Vector2.right;
                break;
            case default:
                rb.linearVelocity = Vector2.zero;
                break;
        }
#else
        if (input.FindAction("Move").enabled)
        {
            moveInput = input.FindAction("Move").ReadValue<Vector2>();
            if (moveInput.magnitude > 0.1f)
                rb.AddForce(moveInput * force, ForceMode2D.Force);
            else
                rb.linearVelocity = Vector2.zero;
        }
        else { }
#endif

        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, character.Stats.MoveSpeed);
    }
    #endregion
}
