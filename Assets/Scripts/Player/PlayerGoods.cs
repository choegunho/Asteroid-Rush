using System;
using UnityEngine;

public class PlayerGoods : MonoBehaviour
{
    [SerializeField] private GoldChangeUIPool _pool;
    private PlayerStat _stat;
    private int _rebirthGoods;
    public int Gold { get; private set; }

    public event Action<float> OnGoldChanged;

    void OnEnable() => Asteroid.OnAsteroidExplode += HandleAsteroidExploded;
    void OnDisable() => Asteroid.OnAsteroidExplode -= HandleAsteroidExploded;

    private void Awake()
    {
        _stat = GetComponent<PlayerStat>();
    }

    private void Start()
    {
        Initialize();
    }

    public void Initialize()
    {
        Gold = 0;
        _rebirthGoods = 0;

        UIManager.Instance.UpdateGoldUI(Gold);
    }

    void HandleAsteroidExploded(int gold)
    {
        int gainedGold = Mathf.RoundToInt(gold * _stat.GoldGain);
        AddGold(gainedGold);
    }

    private void AddGold(int amount)
    {
        Gold += amount;
        _pool.ShowGoldChange(amount);

        UpdateGoldUI();
        OnGoldChanged?.Invoke(Gold);
    }

    private void AddRebirthGoods(int amount)
    {
        _rebirthGoods += amount;
    }

    public bool TrySpend(int amount)
    {
        if (Gold < amount) return false;
        Gold -= amount;
        _pool.ShowGoldChange(-amount);

        OnGoldChanged?.Invoke(Gold);
        UpdateGoldUI();
        return true;
    }

    public void UpdateGoldUI()
    {
        UIManager.Instance.UpdateGoldUI(Gold);
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Gold += 1000000;
            UIManager.Instance.UpdateGoldUI(Gold);
            OnGoldChanged?.Invoke(Gold);
        }
    }
}
