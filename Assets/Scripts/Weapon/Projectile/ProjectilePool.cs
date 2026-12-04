using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ProjectilePool : MonoBehaviour
{
    [SerializeField] private Projectile _prefab;
    [SerializeField] private int _poolSize = 20;
    [SerializeField] private int _maxPoolSize = 50;

    private readonly HashSet<Projectile> _activeProjectiles = new();
    private ObjectPool<Projectile> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<Projectile>(
            CreateProjectile,
            GetProjectile,
            ReleaseProjectile,
            DestroyProjectile,
            true,
            _poolSize,
            _maxPoolSize
        );

        Prewarm();
    }

    private Projectile CreateProjectile()
    {
        return Instantiate(_prefab, transform);
    }

    private void GetProjectile(Projectile projectile)
    {
        projectile.gameObject.SetActive(true);
    }

    private void ReleaseProjectile(Projectile projectile)
    {
        projectile.gameObject.SetActive(false);
    }

    private void DestroyProjectile(Projectile projectile)
    {
        Destroy(projectile.gameObject);
    }

    private void Prewarm()
    {
        Projectile[] projectiles = new Projectile[_poolSize];

        for (int i = 0; i < _poolSize; i++)
        {
            projectiles[i] = _pool.Get();
        }

        for (int i = 0; i < _poolSize; i++)
        {
            _pool.Release(projectiles[i]);
        }
    }

    public void Spawn(Vector2 position, Vector2 direction, float damage)
    {
        Projectile projectile = _pool.Get();

        _activeProjectiles.Add(projectile);

        projectile.transform.position = position;
        projectile.Initialize(direction, this, damage);
    }

    public void Release(Projectile projectile)
    {
        if (!_activeProjectiles.Remove(projectile)) return;

        _pool.Release(projectile);
    }

    public void ReturnAllToPool()
    {
        Projectile[] projectiles = new Projectile[_activeProjectiles.Count];
        _activeProjectiles.CopyTo(projectiles);

        foreach (Projectile projectile in projectiles)
        {
            Release(projectile);
        }
    }
}
