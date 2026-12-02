using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public enum ProjectileType
{
    Bullet,
    Missile,
    Plasma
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

    private Dictionary<ProjectileType, ProjectilePool> _poolDictionary;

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

    public void Spawn(ProjectileType type, Vector2 position, Vector2 direction, float attackPower)
    {
        if (!_poolDictionary.TryGetValue(type, out ProjectilePool pool))
        {
            Debug.LogWarning($"Can't Found Pool: {type}");
            return;
        }

        pool.Spawn(position, direction, attackPower);
    }
}
