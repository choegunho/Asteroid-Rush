using UnityEngine;
using System.Collections.Generic;
using System;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }

    [SerializeField] private float _spawnRadius = 10f;
    [SerializeField] private Transform _spawnCenter;
    [SerializeField] private LayerMask _asteroidLayer;
    [SerializeField] private float _minDistance = 2f;
    [SerializeField] private AsteroidPool _pool;
    [SerializeField] private StageManager _stage;
    [SerializeField] private StageBalance _balance;
    private int _alive;
    private int _maxAttempts = 30;

    public event Action OnAllCleared;

    void OnEnable()
    {
        _stage.OnStageStart += Spawn;
        Asteroid.OnAsteroidExplode += HandleAsteroidExplode;
    }
    void OnDisable()
    {
        _stage.OnStageStart -= Spawn;
        Asteroid.OnAsteroidExplode -= HandleAsteroidExplode;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void HandleAsteroidExplode(int gold)
    {
        if (_alive <= 0) return;
        _alive--;
        if (_alive == 0) OnAllCleared?.Invoke();
    }

    private Vector2 GetRandomSpawnPosition(List<Vector2> reservedPositions)
    {
        for (int i = 0; i < _maxAttempts; i++)
        {
            Vector2 position =
                (Vector2)_spawnCenter.position +
                UnityEngine.Random.insideUnitCircle * _spawnRadius;

            bool isClose = false;

            foreach (Vector2 reserved in reservedPositions)
            {
                if (Vector2.Distance(position, reserved) < _minDistance)
                {
                    isClose = true;
                    break;
                }
            }

            if (isClose)
                continue;

            Collider2D[] colliders = Physics2D.OverlapCircleAll(
                position,
                _minDistance,
                _asteroidLayer
            );

            if (colliders.Length == 0)
                return position;
        }

        return Vector2.positiveInfinity;
    }
    public void Spawn(int stage)
    {
        _alive = 0;
        List<Vector2> reservedPositions = new List<Vector2>();

        int count = _balance.GetCount(stage);
        float maxHealth = _balance.GetHp(stage);

        Vector2 position;

        for (int i = 0; i < count; i++)
        {
            position = GetRandomSpawnPosition(reservedPositions);

            if (float.IsInfinity(position.x))
                continue;

            reservedPositions.Add(position);

            int gold = _balance.GetGold(stage);
            _pool.Spawn(position, gold, maxHealth);
            _alive++;

            Physics2D.SyncTransforms();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _spawnRadius);
    }
}
