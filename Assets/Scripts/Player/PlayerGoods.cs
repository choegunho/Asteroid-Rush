using System;
using UnityEngine;

public class PlayerGoods : MonoBehaviour
{
    private PlayerStat _stat;
    private RebirthStat _rebirthStat;
    public int Gold { get; private set; }

    public event Action<float> OnGoldChanged;

    void OnEnable() => Asteroid.OnAsteroidExplode += HandleAsteroidExploded;
    void OnDisable() => Asteroid.OnAsteroidExplode -= HandleAsteroidExploded;

    private void Awake()
    {
        _stat = GetComponent<PlayerStat>();
        _rebirthStat = GetComponent<RebirthStat>();
    }

    private void Start()
    {
        Init();
    }

    public void Init()
    {
        Gold = 0;

        UIManager.Instance.UpdateGoldUI(Gold);
    }

    public void ResetGold()
    {
        Gold = 0;
        UIManager.Instance.UpdateGoldUI(Gold);
        OnGoldChanged?.Invoke(Gold);
    }

    void HandleAsteroidExploded(int gold)
    {
        int gainedGold = Mathf.RoundToInt(gold * _stat.GoldGain * _rebirthStat.GetMultiplier(StatType.GoldGain));
        AddGold(gainedGold);
    }

    public void AddGold(int amount)
    {
        Gold += amount;

        UpdateGoldUI();
        OnGoldChanged?.Invoke(Gold);
    }

    public void SetGold(int gold)
    {
        Gold = gold;
        UIManager.Instance.UpdateGoldUI(Gold);
        OnGoldChanged?.Invoke(Gold);
    }

    public bool TrySpend(int amount)
    {
        if (Gold < amount) return false;
        Gold -= amount;

        OnGoldChanged?.Invoke(Gold);
        UpdateGoldUI();
        return true;
    }

    public void UpdateGoldUI()
    {
        UIManager.Instance.UpdateGoldUI(Gold);
    }
}
