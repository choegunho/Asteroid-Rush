using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _stageText;
    [SerializeField] private TextMeshProUGUI _rebirthPointText;
    [SerializeField] private Upgrade _upgrade;
    [SerializeField] private RebirthUpgrade _rebirthUpgrade;
    [SerializeField] private Player _player;
    [SerializeField] private UpgradeButtonUI[] _upgradeButtons;
    [SerializeField] private RebirthUpgradeUI[] _rebirthButtons;
    [SerializeField] private GameObject _weaponInventory;

    private PlayerStat _stat;
    private PlayerGoods _goods;
    private RebirthStat _rebirth;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        _stat = _player.GetComponent<PlayerStat>();
        _goods = _player.GetComponent<PlayerGoods>();
        _rebirth = _player.GetComponent<RebirthStat>();
    }

    void Start()
    {
        foreach (var button in _upgradeButtons)
        {
            button.Init(_upgrade, _stat, _goods);
        }

        foreach (var button in _rebirthButtons)
        {
            button.Init(_rebirthUpgrade, _rebirth);
        }
    }

    public void UpdateGoldUI(int gold)
    {
        _goldText.text = $"{gold}";
    }

    public void UpdateStageUI(int stage)
    {
        _stageText.text = $"Stage: {stage}";
    }

    public void UpdateRebirthPoint(int point)
    {
        _rebirthPointText.text = $"{point}";
    }

    public void OpenPanel(GameObject panel) => panel.SetActive(true);
    public void ClosePanel(GameObject panel) => panel.SetActive(false);
}