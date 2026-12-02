using Unity.Mathematics;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Move")]
    [SerializeField] private float _moveSpeed = 1f;
    [SerializeField] private float _attackRange = 4f;
    [SerializeField] private float _rotationSpeed = 360f;
    [SerializeField] private float _minDistance = 1f;

    [Header("Attack")]
    [SerializeField] private Transform _firePoint;
    [SerializeField] private ProjectileType _currentProjectile = ProjectileType.Bullet;

    [Header("Target")]
    [SerializeField] private LayerMask _targetLayer;

    private PlayerStat _stat;
    private PlayerGoods _goods;

    private Rigidbody2D _rb;
    private Transform _attackTarget;
    private Transform _moveTarget;
    private float _attackTimer;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _stat = GetComponent<PlayerStat>();
        _goods = GetComponent<PlayerGoods>();
    }

    private void Update()
    {
        FindTarget();

        if (_attackTarget == null)
        {
            _attackTarget = _moveTarget;
        }
        Attack();
    }

    private void FixedUpdate()
    {
        MoveToTarget();
    }

    private void FindTarget()
    {
        Collider2D[] asteroids = Physics2D.OverlapCircleAll(transform.position, 100f, _targetLayer);

        float colsestDistance = float.MaxValue;
        Transform closestTarget = null;

        foreach (Collider2D collider in asteroids)
        {
            Asteroid asteroid = collider.GetComponent<Asteroid>();
            if (asteroid == null || !asteroid.IsActive) continue;

            Transform target = asteroid.transform;

            if (target == _attackTarget) return;

            float distance = Vector2.Distance(transform.position, asteroid.transform.position);

            if (distance < colsestDistance)
            {
                colsestDistance = distance;
                closestTarget = asteroid.transform;
            }
        }

        _moveTarget = closestTarget;
    }

    private void MoveToTarget()
    {
        if (_moveTarget == null)
        {
            return;
        }

        if (!_moveTarget.gameObject.activeInHierarchy)
        {
            _moveTarget = null;
            return;
        }

        Vector2 direction = ((Vector2)_moveTarget.position - _rb.position).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _rotationSpeed * Time.fixedDeltaTime);

        float distance = Vector2.Distance(_rb.position, _moveTarget.position);

        if (distance <= _minDistance)
        {
            return;
        }

        Vector2 nextPosition = _rb.position + direction * _moveSpeed * Time.fixedDeltaTime;

        _rb.MovePosition(nextPosition);
    }

    private void Attack()
    {
        if (_attackTarget == null) return;

        Asteroid asteroid = _attackTarget.GetComponent<Asteroid>();

        if (!asteroid.IsActive)
        {
            _attackTarget = null;
            return;
        }

        float distance = Vector2.Distance(transform.position, _attackTarget.position);

        if (distance > _attackRange) return;

        float attackSpeed = Mathf.Max(_stat.AttackSpeed, 0.1f);
        float attackinterval = 1f / attackSpeed;

        _attackTimer += Time.deltaTime;

        if (_attackTimer < attackinterval) return;

        _attackTimer -= attackinterval;

        Vector2 direction = ((Vector2)_attackTarget.position - (Vector2)_firePoint.position).normalized;

        ProjectilePoolManager.Instance.Spawn(_currentProjectile, _firePoint.position, direction, _stat.AttackPower);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _attackRange);
    }
}
