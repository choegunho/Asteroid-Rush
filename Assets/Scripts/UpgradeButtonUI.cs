using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButtonUI : MonoBehaviour
{
    [SerializeField] private StatType _type;
    [SerializeField] private Button _button;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _costText;

    private Upgrade _upgrade;
    private PlayerStat _stat;
    private PlayerGoods _goods;

    public void Init(Upgrade upgrade, PlayerStat stat, PlayerGoods goods)
    {
        _upgrade = upgrade;
        _stat = stat;
        _goods = goods;

        _button.onClick.AddListener(() => _upgrade.TryUpgrade(_type));
        _stat.OnStatChanged += OnStatChanged;
        _goods.OnGoldChanged += OnGoldChanged;
        Refresh();
    }

    void OnDestroy()
    {
        _button.onClick.RemoveAllListeners();
        if (_stat != null) _stat.OnStatChanged -= OnStatChanged;
        if (_goods != null) _goods.OnGoldChanged -= OnGoldChanged;
    }

    void OnStatChanged(StatType type) { if (_type == type) Refresh(); }

    void OnGoldChanged(float _) => Refresh();

    private void Refresh()
    {
        var data = _stat.Find(_type);
        int level = _stat.GetLevel(_type);
        bool isMax = level >= data.maxLevel;
        Debug.Log(_goods.Gold);

        _levelText.text = isMax ? "MAX" : $"Lv: {level}";
        _costText.text = isMax ? "-" : data.GetCost(level).ToString();
        _button.interactable = !isMax && _goods.Gold >= data.GetCost(level);
    }
}
