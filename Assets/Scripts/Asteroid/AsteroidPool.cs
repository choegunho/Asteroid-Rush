using UnityEngine;
using UnityEngine.Pool;

public class AsteroidPool : MonoBehaviour
{
    [SerializeField] private Asteroid _prefab;
    [SerializeField] private int _poolSize = 50;
    [SerializeField] private int _maxPoolSize = 50;

    private ObjectPool<Asteroid> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<Asteroid>(
            CreateAsteroid,
            GetAsteroid,
            ReleaseAsteroid,
            DestroyAsteroid,
            true,
            _poolSize,
            _maxPoolSize
        );

        Prewarm();
    }

    private Asteroid CreateAsteroid()
    {
        Asteroid asteroid = Instantiate(_prefab, transform);

        return asteroid;
    }

    private void GetAsteroid(Asteroid asteroid)
    {
        asteroid.gameObject.SetActive(true);
    }

    private void ReleaseAsteroid(Asteroid asteroid)
    {
        asteroid.gameObject.SetActive(false);
    }

    private void DestroyAsteroid(Asteroid asteroid)
    {
        Destroy(asteroid.gameObject);
    }

    private void Prewarm()
    {
        Asteroid[] asteroids = new Asteroid[_poolSize];

        for (int i = 0; i < _poolSize; i++)
        {
            asteroids[i] = _pool.Get();
        }

        for (int i = 0; i < _poolSize; i++)
        {
            _pool.Release(asteroids[i]);
        }
    }

    public void Spawn(Vector2 position, float gold, float maxHealth)
    {
        Asteroid asteroid = _pool.Get();

        asteroid.transform.position = position;
        asteroid.Initialize(maxHealth, gold, this);
    }

    public void Release(Asteroid asteroid)
    {
        _pool.Release(asteroid);
    }
}
