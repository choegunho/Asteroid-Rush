using Unity.VisualScripting;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] protected float _speed = 8f;
    [SerializeField] protected float _damage = 1f;
    [SerializeField] protected float _lifeTime = 3f;

    protected Rigidbody2D _rb;
    protected Vector2 _direction;

    private ProjectilePool _pool;
    private float _lifeTimer;
    private bool _isActive;

    private void Awake()
    {

    }

    protected virtual void OnSpawn()
    {

    }

    protected virtual void FixedUpdate()
    {

    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {

    }

    protected void ReturnToPool()
    {

    }
}
