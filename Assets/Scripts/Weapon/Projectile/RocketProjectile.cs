using UnityEngine;

public class RocketProjectile : Projectile
{
    private float _explodeRadius = 1.5f;
    private Animator _animator;
    private bool _isExploding;

    protected override void Awake()
    {
        base.Awake();
        _animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        _isExploding = false;
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (!_isActive || !other.CompareTag("Asteroid")) return;

        _isExploding = true;
        _animator.SetTrigger("Explosion");
        Explode();
    }

    private void Explode()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, _explodeRadius);

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Asteroid")) continue;

            Asteroid asteroid = hit.GetComponent<Asteroid>();
            if (asteroid != null && asteroid.IsActive)
            {
                asteroid.GetDamage(_damage);
            }
        }
    }

    protected override void FixedUpdate()
    {
        if (_isExploding) return;
        base.FixedUpdate();
    }

    protected override void ReturnToPool()
    {
        base.ReturnToPool();
    }
}
