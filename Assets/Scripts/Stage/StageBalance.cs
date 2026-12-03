using UnityEngine;

[CreateAssetMenu]
public class StageBalance : ScriptableObject
{
    public float baseHp = 10;
    public float hpGrowth = 1.134f;
    public int baseCount = 20;
    public int maxCount = 70;
    public float goldGrowth = 1.10f;

    public float GetHp(int stage) => baseHp * Mathf.Pow(hpGrowth, stage - 1);
    public int GetCount(int stage) => Mathf.Min(baseCount + stage / 2, maxCount);
    public int GetGold(int stage)
    {
        int randomGold = Random.Range(12, 18);
        return Mathf.RoundToInt(randomGold * Mathf.Pow(goldGrowth, stage - 1));
    }
}
