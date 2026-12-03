using UnityEngine;

public enum StatType { AttackPower, AttackSpeed, GoldGain }

[CreateAssetMenu(fileName = "UpgradeData", menuName = "UpgradeData", order = 0)]
public class UpgradeData : ScriptableObject
{
    public StatType type;
    public int maxLevel = 100;
    public float baseValue;
    public float valuePerLevel;
    public int baseCost = 100;
    public float costGrowth = 1.3f;

    public float GetValue(int level) => baseValue + valuePerLevel * level;
    public int GetCost(int level) => Mathf.RoundToInt(baseCost * Mathf.Pow(costGrowth, level));
}
