using UnityEngine;

public class RebirthUpgrade : MonoBehaviour
{
    [SerializeField] private RebirthStat _stat;

    public bool TryUpdrade(StatType type)
    {
        var data = _stat.Find(type);
        int level = _stat.GetLevel(type);
        if (level >= data.maxLevel) return false;
        if (!_stat.TrySpend(data.GetCost(level))) return false;

        _stat.SetLevel(type, level + 1);
        return true;
    }
}
