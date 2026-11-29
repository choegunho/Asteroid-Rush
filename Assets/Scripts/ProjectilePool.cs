using UnityEngine;
using UnityEngine.Pool;

public class ProjectilePool : MonoBehaviour
{
    [SerializeField] private Projectile _prefab;
    [SerializeField] private int _poolSize = 20;
    [SerializeField] private int _maxPoolSize = 50;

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
    }

    private Projectile CreateProjectile()
    {
        return Instantiate(_prefab, transform);
    }

    private void GetProjectile(Projectile projectile)
    {

    }

    private void ReleaseProjectile(Projectile projectile)
    {

    }

    private void DestroyProjectile(Projectile projectile)
    {

    }

    private void ExpandPool()
    {

    }

    public void Spawn(Vector2 position, Vector2 direction)
    {

    }

    public void Release(Projectile projectile)
    {

    }
}
