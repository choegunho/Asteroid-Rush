using Unity.Mathematics;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Move")]
    [SerializeField] private float _moveSpeed = 1f;
    [SerializeField] private float _attackRange = 2f;
    [SerializeField] private float _rotationSpeed = 360f;

    [Header("Attack")]
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _attackInterval = 1f;
    [SerializeField] private ProjectileType _currentProjectile = ProjectileType.Bullet;

    [Header("Target")]
    [SerializeField] private LayerMask _targetLayer;

    private Rigidbody2D _rb;
    private Transform _target;
    private float _attackTimer;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        FindTarget();
        Attack();
    }

    private void FixedUpdate()
    {
        MoveToTarget();
    }

    private void FindTarget()
    {
        if (_target != null)
        {
            return;
        }

        Collider2D[] asteroids = Physics2D.OverlapCircleAll(transform.position, 100f, _targetLayer);

        float colsestDistance = float.MaxValue;
        Transform closestTarget = null;

        foreach (Collider2D asteroid in asteroids)
        {
            float distance = Vector2.Distance(transform.position, asteroid.transform.position);

            if (distance < colsestDistance)
            {
                colsestDistance = distance;
                closestTarget = asteroid.transform;
                Debug.Log("Target: " + closestTarget);
            }
        }

        _target = closestTarget;
    }

    private void MoveToTarget()
    {
        if (_target == null)
        {
            return;
        }

        Vector2 direction = ((Vector2)_target.position - _rb.position).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _rotationSpeed * Time.fixedDeltaTime);

        float distance = Vector2.Distance(_rb.position, _target.position);

        if (distance <= _attackRange) return;

        Vector2 nextPosition = _rb.position + direction * _moveSpeed * Time.fixedDeltaTime;

        _rb.MovePosition(nextPosition);
    }

    private void Attack()
    {
        if (_target == null)
        {
            _attackTimer = 0f;
            return;
        }

        float distance = Vector2.Distance(transform.position, _target.transform.position);

        if (distance > _attackRange) return;

        _attackTimer += Time.deltaTime;

        if (_attackTimer < _attackInterval) return;

        _attackTimer = 0f;

        Vector2 direction = ((Vector2)_target.position - (Vector2)_firePoint.position).normalized;

        ProjectilePoolManager.Instance.Spawn(_currentProjectile, _firePoint.position, direction);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _attackRange);
    }
}
