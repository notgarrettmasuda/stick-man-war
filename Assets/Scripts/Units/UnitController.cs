using UnityEngine;

public class UnitController : MonoBehaviour
{
    [Header("Runtime (set by spawner)")]
    public bool isUserTeam;        // true = user (left → right), false = enemy (right → left)
    public UnitStats stats;

    private float _hp;
    private float _attackTimer;

    private UnitController _targetUnit;
    private BaseController _targetBase;
    private GameManager _gm;

    private void Start()
    {
        if (stats == null)
        {
            Debug.LogError("UnitController missing UnitStats.");
            enabled = false;
            return;
        }

        _hp = stats.maxHealth;
        _attackTimer = 0f;

        // Cache GameManager once (Unity 6 safe)
        _gm = Object.FindFirstObjectByType<GameManager>();

        // Optional: flip sprite so units face movement direction
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            // User goes right (default facing right), enemy goes left (flip)
            sr.flipX = !isUserTeam;
        }
    }

    private void Update()
    {
        if (stats == null) return;
        if (_gm != null && _gm.IsEnded) return;

        _attackTimer -= Time.deltaTime;

        AcquireTargets();

        if (_targetUnit != null)
        {
            float dist = Vector2.Distance(transform.position, _targetUnit.transform.position);
            if (dist > stats.attackRange)
            {
                MoveTowards(_targetUnit.transform.position);
            }
            else
            {
                TryAttackUnit(_targetUnit);
            }
        }
        else if (_targetBase != null)
        {
            float dist = Vector2.Distance(transform.position, _targetBase.transform.position);
            if (dist > stats.attackRange)
            {
                MoveTowards(_targetBase.transform.position);
            }
            else
            {
                TryAttackBase(_targetBase);
            }
        }
        else
        {
            // DEFAULT marching behavior (FLIPPED from previous):
            // User goes RIGHT, Enemy goes LEFT
            Vector3 dir = isUserTeam ? Vector3.right : Vector3.left;
            transform.position += dir * stats.moveSpeed * Time.deltaTime;
        }
    }

    private void MoveTowards(Vector3 pos)
    {
        Vector3 dir = (pos - transform.position).normalized;
        transform.position += dir * stats.moveSpeed * Time.deltaTime;
    }

    private void AcquireTargets()
    {
        _targetUnit = null;
        float bestDist = float.MaxValue;

        UnitController[] allUnits =
            Object.FindObjectsByType<UnitController>(FindObjectsSortMode.None);

        foreach (var u in allUnits)
        {
            if (u == this) continue;
            if (u.isUserTeam == this.isUserTeam) continue;

            float d = Vector2.Distance(transform.position, u.transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                _targetUnit = u;
            }
        }

        // If no unit target, aim for base
        if (_targetUnit == null && _gm != null)
        {
            // For left->right user units, enemy base should be on the RIGHT.
            // Enemy units (right->left) should target user base on the LEFT.
            _targetBase = isUserTeam ? _gm.enemyBase : _gm.userBase;
        }
        else
        {
            _targetBase = null;
        }
    }

    private void TryAttackUnit(UnitController enemy)
    {
        if (enemy == null) return;
        if (_attackTimer > 0f) return;

        float dmg = ComputeDamageAgainst(enemy.stats.type);
        enemy.TakeDamage(dmg);

        _attackTimer = stats.attackCooldown;
    }

    private void TryAttackBase(BaseController baseCtrl)
    {
        if (baseCtrl == null) return;
        if (_attackTimer > 0f) return;

        baseCtrl.TakeDamage(stats.damage);
        _attackTimer = stats.attackCooldown;
    }

    private float ComputeDamageAgainst(UnitType targetType)
    {
        if (IsStrongAgainst(stats.type, targetType))
            return stats.damage * stats.strongMultiplier;

        if (IsWeakAgainst(stats.type, targetType))
            return stats.damage * stats.weakMultiplier;

        return stats.damage;
    }

    private bool IsStrongAgainst(UnitType a, UnitType b)
    {
        return (a == UnitType.Rock && b == UnitType.Scissors)
            || (a == UnitType.Scissors && b == UnitType.Paper)
            || (a == UnitType.Paper && b == UnitType.Rock);
    }

    private bool IsWeakAgainst(UnitType a, UnitType b)
    {
        return (a == UnitType.Rock && b == UnitType.Paper)
            || (a == UnitType.Scissors && b == UnitType.Rock)
            || (a == UnitType.Paper && b == UnitType.Scissors);
    }

    public void TakeDamage(float amount)
    {
        _hp -= amount;
        if (_hp <= 0f)
        {
            Destroy(gameObject);
        }
    }
}
