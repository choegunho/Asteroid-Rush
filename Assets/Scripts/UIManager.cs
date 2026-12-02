using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private Upgrade _upgrade;
    [SerializeField] private PlayerStat _stat;
    [SerializeField] private PlayerGoods _goods;
    [SerializeField] private UpgradeButtonUI[] _upgradeButtons;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        foreach (var button in _upgradeButtons)
        {
            button.Init(_upgrade, _stat, _goods);
        }
    }

    public void UpdateGoldUI(float gold)
    {
        _goldText.text = $"{gold}";
    }
}
