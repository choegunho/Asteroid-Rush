using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStat : MonoBehaviour
{
    [SerializeField] private UpgradeData[] upgrades;
    private readonly Dictionary<StatType, int> levels = new Dictionary<StatType, int>();

    public event Action<StatType> OnStatChanged;

    public int GetLevel(StatType type) => levels.TryGetValue(type, out var level) ? level : 0;

    public float GetValue(StatType type) => Find(type).GetValue(GetLevel(type));

    public void SetLevel(StatType type, int level)
    {
        levels[type] = level;
        OnStatChanged?.Invoke(type);
    }

    public void ResetStat()
    {
        foreach (StatType type in Enum.GetValues(typeof(StatType)))
            SetLevel(type, 0);
    }

    public UpgradeData Find(StatType t) => Array.Find(upgrades, u => u.type == t);

    public float AttackPower => GetValue(StatType.AttackPower);
    public float AttackSpeed => GetValue(StatType.AttackSpeed);
    public float GoldGain => GetValue(StatType.GoldGain);
}
