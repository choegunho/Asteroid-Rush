using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RebirthUpgradeUI : MonoBehaviour
{
    [SerializeField] private StatType _type;
    [SerializeField] private Button _button;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _costText;

    private RebirthUpgrade _upgrade;
    private RebirthStat _stat;

    public void Init(RebirthUpgrade upgrade, RebirthStat stat)
    {
        _upgrade = upgrade;
        _stat = stat;

        _button.onClick.AddListener(() => _upgrade.TryUpdrade(_type));
        _stat.OnStatChanged += OnStatChanged;
        _stat.OnPointsChanged += OnPointsChanged;
        Refresh();
    }

    void OnDestroy()
    {
        _button.onClick.RemoveAllListeners();
        if (_stat != null)
        {
            _stat.OnStatChanged -= OnStatChanged;
            _stat.OnPointsChanged -= OnPointsChanged;
        }
    }

    void OnStatChanged(StatType type) { if (_type == type) Refresh(); }
    void OnPointsChanged(int _) => Refresh();

    private void Refresh()
    {
        var data = _stat.Find(_type);
        int level = _stat.GetLevel(_type);
        bool isMax = level >= data.maxLevel;

        _levelText.text = isMax ? "MAX" : $"Lv: {level}";
        _costText.text = isMax ? "-" : data.GetCost(level).ToString();
        _button.interactable = !isMax && _stat.Points >= data.GetCost(level);
    }
}
