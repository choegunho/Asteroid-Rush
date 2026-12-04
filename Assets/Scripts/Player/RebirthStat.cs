using System;
using System.Collections.Generic;
using UnityEngine;

public class RebirthStat : MonoBehaviour
{
    [SerializeField] private UpgradeData[] _datas;

    private readonly Dictionary<StatType, int> _levels = new();

    public int Points { get; private set; }

    public event Action<StatType> OnStatChanged;
    public event Action<int> OnPointsChanged;

    private void Start()
    {
        Init();
    }

    public void Init()
    {
        Points = 0;
        UIManager.Instance.UpdateRebirthPoint(Points);
    }

    public UpgradeData Find(StatType type) => Array.Find(_datas, d => d.type == type);

    public int GetLevel(StatType type) => _levels.TryGetValue(type, out int level) ? level : 0;

    public void SetLevel(StatType type, int level)
    {
        _levels[type] = level;
        OnStatChanged?.Invoke(type);
    }

    public float GetMultiplier(StatType type)
    {
        var data = Find(type);
        return data == null ? 1f : data.GetValue(GetLevel(type));
    }

    public void AddPoints(int amount)
    {
        Points += amount;
        OnPointsChanged?.Invoke(Points);
        UIManager.Instance.UpdateRebirthPoint(Points);
    }

    public bool TrySpend(int amount)
    {
        if (Points < amount) return false;
        Points -= amount;
        OnPointsChanged?.Invoke(Points);
        UIManager.Instance.UpdateRebirthPoint(Points);
        return true;
    }

    public void Load(int points, List<StatSave> levels)
    {
        Points = Points;
        OnPointsChanged?.Invoke(Points);
        foreach (var s in levels)
        {
            SetLevel(s.type, s.level);
        }
    }
}
