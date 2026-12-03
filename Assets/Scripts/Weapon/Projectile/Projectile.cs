using Unity.VisualScripting;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] protected float _speed = 8f;
    [SerializeField] protected float _lifeTime = 3f;

    protected float _damage;

    protected Rigidbody2D _rb;
    protected Vector2 _direction;

    protected ProjectilePool _pool;
    protected float _lifeTimer;
    protected bool _isActive;

    protected virtual void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Vector2 direction, ProjectilePool pool, float damage)
    {
        _pool = pool;
        _direction = direction.normalized;
        _lifeTimer = _lifeTime;
        _isActive = true;
        _damage = damage;

        _rb.position = transform.position;
        _rb.linearVelocity = Vector2.zero;

        float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    protected virtual void OnSpawn()
    {

    }

    protected virtual void FixedUpdate()
    {
        if (!_isActive) return;

        _lifeTimer -= Time.fixedDeltaTime;

        if (_lifeTimer <= 0f)
        {
            ReturnToPool();
            return;
        }

        _rb.MovePosition(_rb.position + _direction * _speed * Time.fixedDeltaTime);
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (!_isActive || !other.CompareTag("Asteroid")) return;

        Asteroid asteroid = other.GetComponent<Asteroid>();

        if (asteroid != null)
        {
            asteroid.GetDamage(_damage);
        }

        ReturnToPool();
    }

    protected virtual void ReturnToPool()
    {
        if (!_isActive)
        {
            return;
        }

        _isActive = false;
        _pool.Release(this);
    }
}
