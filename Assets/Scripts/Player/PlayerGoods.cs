using System;
using UnityEngine;

public class PlayerGoods : MonoBehaviour
{
    private PlayerStat _stat;
    private float _rebirthGoods;
    public float Gold { get; private set; }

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

    void HandleAsteroidExploded(float gold)
    {
        float gainedGold = Mathf.RoundToInt(gold * _stat.GoldGain);
        AddGold(gainedGold);
    }

    private void AddGold(float amount)
    {
        Gold += amount;
        UIManager.Instance.UpdateGoldUI(Gold);
        OnGoldChanged?.Invoke(Gold);
    }

    private void AddRebirthGoods(float amount)
    {
        _rebirthGoods += amount;
    }

    public bool TrySpend(float amount)
    {
        if (Gold < amount) return false;
        Gold -= amount;
        OnGoldChanged?.Invoke(Gold);
        UIManager.Instance.UpdateGoldUI(Gold);
        return true;
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Gold += 1000000f;
            UIManager.Instance.UpdateGoldUI(Gold);
            OnGoldChanged?.Invoke(Gold);
        }
    }
}
