using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public enum ProjectileType
{
    Bullet,
    Rocket,
}
public class ProjectilePoolManager : MonoBehaviour
{
    public static ProjectilePoolManager Instance { get; private set; }

    [System.Serializable]
    public class PoolEntry
    {
        public ProjectileType type;
        public ProjectilePool pool;
    }

    [SerializeField] private List<PoolEntry> _pools;
    [SerializeField] private StageManager _stage;

    private Dictionary<ProjectileType, ProjectilePool> _poolDictionary;

    void OnEnable() => _stage.OnStageEnd += ReturnAllToPool;
    void OnDisable() => _stage.OnStageEnd -= ReturnAllToPool;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        _poolDictionary = new Dictionary<ProjectileType, ProjectilePool>();

        foreach (PoolEntry entry in _pools)
        {
            _poolDictionary.Add(entry.type, entry.pool);
        }
    }

    public void Spawn(ProjectileType type, Vector2 position, Vector2 direction, float damage)
    {
        if (!_poolDictionary.TryGetValue(type, out ProjectilePool pool))
        {
            Debug.LogWarning($"Can't Found Pool: {type}");
            return;
        }

        pool.Spawn(position, direction, damage);
    }

    public void ReturnAllToPool()
    {
        foreach (var p in _pools)
        {
            p.pool.ReturnAllToPool();
        }
    }
}
