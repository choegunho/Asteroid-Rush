using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Rebirth : MonoBehaviour
{
    [SerializeField] private int _firstRebirthStage = 5;
    [SerializeField] private StageManager _stageManager;
    [SerializeField] private int _baseReward = 10;
    [SerializeField] private Player _player;
    [SerializeField] private Button _rebirthButton;
    [SerializeField] private TextMeshProUGUI _stageText;

    private PlayerStat _stat;
    private PlayerGoods _goods;
    private RebirthStat _rebirth;
    private WeaponInventory _weapons;

    public bool _canRebirth => _stageManager.CurrentStage >= _firstRebirthStage;

    private void Awake()
    {
        _stat = _player.GetComponent<PlayerStat>();
        _goods = _player.GetComponent<PlayerGoods>();
        _rebirth = _player.GetComponent<RebirthStat>();
        _weapons = _player.GetComponent<WeaponInventory>();
    }

    private void OnEnable()
    {
        _rebirthButton.onClick.AddListener(() => OnClickRebirthButton());
        _stageManager.OnStageStart += ActivateButton;
    }

    private void OnDisable()
    {
        _rebirthButton.onClick.RemoveAllListeners();
        _stageManager.OnStageStart -= ActivateButton;
    }

    public void OnClickRebirthButton()
    {
        if (!_canRebirth) return;

        int reward = GetRebirthReward(_stageManager.CurrentStage);
        _rebirth.AddPoints(reward);

        _stat.ResetStat();
        _goods.ResetGold();
        _weapons.ResetWeapon();
        _stageManager.ResetToFirstStage();
    }

    private void ActivateButton(int _)
    {
        _rebirthButton.interactable = _canRebirth;
        _stageText.gameObject.SetActive(!_canRebirth);
    }

    private int GetRebirthReward(int stage)
    {
        return _baseReward + Mathf.FloorToInt(Mathf.Pow(stage - _firstRebirthStage, 1.5f));
    }
}
