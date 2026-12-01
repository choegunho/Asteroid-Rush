using UnityEngine;
using System.Collections.Generic;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }

    [SerializeField] private float _spawnRadius = 10f;
    [SerializeField] private Transform _spawnCenter;
    [SerializeField] private LayerMask _asteroidLayer;
    [SerializeField] private float _minDistance = 2f;
    [SerializeField] private float _baseHealth = 100f;
    [SerializeField] private int _spawnCount = 50;
    [SerializeField] private AsteroidPool _pool;
    private int _maxAttempts = 30;
    private float _healthIncreaseRate = 0.2f;

    private float _money;
    private float _moneyIncreaseRate = 0.2f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Debug.Log("SpawnManager Awake");
    }

    private Vector2 GetRandomSpawnPosition(List<Vector2> reservedPositions)
    {
        for (int i = 0; i < _maxAttempts; i++)
        {
            Vector2 position =
                (Vector2)_spawnCenter.position +
                Random.insideUnitCircle * _spawnRadius;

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

    public float ChangeStage(int stage)
    {
        return _baseHealth * Mathf.Pow(1f + _healthIncreaseRate, stage - 1);
    }

    public void Spawn()
    {
        List<Vector2> reservedPositions = new List<Vector2>();

        float maxHealth = ChangeStage(GameManager.Instance.Stage);
        Vector2 position;
        for (int i = 0; i < _spawnCount; i++)
        {
            position = GetRandomSpawnPosition(reservedPositions);

            if (float.IsInfinity(position.x))
                continue;

            reservedPositions.Add(position);

            _pool.Spawn(position, maxHealth);

            Physics2D.SyncTransforms();
        }
    }
}
