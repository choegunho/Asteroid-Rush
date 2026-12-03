using UnityEngine;

public class Upgrade : MonoBehaviour
{
    [SerializeField] private PlayerStat _stat;
    [SerializeField] private PlayerGoods _goods;

    public bool TryUpgrade(StatType type)
    {
        var data = _stat.Find(type);
        int level = _stat.GetLevel(type);
        if (level >= data.maxLevel) return false;
        if (!_goods.TrySpend(data.GetCost(level))) return false;

        _stat.SetLevel(type, level + 1);
        return true;
    }
}
