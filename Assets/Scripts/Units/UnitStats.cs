using UnityEngine;

[CreateAssetMenu(menuName = "StickWar/Unit Stats")]
public class UnitStats : ScriptableObject
{
    public string unitName = "Unit";
    public UnitType type = UnitType.Neutral;

    public int cost = 25;

    public float maxHealth = 20f;
    public float damage = 5f;
    public float attackRange = 0.8f;
    public float attackCooldown = 0.8f;

    public float moveSpeed = 2f;

    [Header("Type System Multipliers")]
    [Tooltip("Damage multiplier when this unit is strong vs the target.")]
    public float strongMultiplier = 1.5f;

    [Tooltip("Damage multiplier when this unit is weak vs the target.")]
    public float weakMultiplier = 0.75f;
}
