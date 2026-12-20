using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    [SerializeField] private StageManager _stage;
    [SerializeField] private PlayerStat _stat;
    [SerializeField] private PlayerGoods _goods;
    [SerializeField] private WeaponInventory _weapons;
    [SerializeField] private WeaponDatabase _db;
    [SerializeField] private RebirthStat _rebirth;

    private string PathName => Path.Combine(Application.persistentDataPath, "save.json");

    void OnEnable() => _stage.OnStageStart += OnStageStart;
    void OnDisable() => _stage.OnStageStart -= OnStageStart;

    void OnStageStart(int stage) => Save();
    void OnApplicationPause(bool paused) { if (paused) Save(); }
    void OnApplicationQuit() => Save();

    public void Save()
    {
        var data = new SaveData
        {
            stage = _stage.CurrentStage,
            gold = _goods.Gold,
            rebirthPoints = _rebirth.Points,
            weapons = new string[WeaponInventory.TotalCount]
        };

        foreach (StatType type in System.Enum.GetValues(typeof(StatType)))
        {
            data.stats.Add(new StatSave { type = type, level = _stat.GetLevel(type) });
            data.rebirthStats.Add(new StatSave { type = type, level = _rebirth.GetLevel(type) });
        }

        for (int i = 0; i < data.weapons.Length; i++)
        {
            var w = _weapons.Get(i);
            data.weapons[i] = w != null ? w.name : "";
        }

        File.WriteAllText(PathName, JsonUtility.ToJson(data));
    }

    public bool Load()
    {
        if (!File.Exists(PathName)) return false;

        SaveData data;
        try { data = JsonUtility.FromJson<SaveData>(File.ReadAllText(PathName)); }
        catch { return false; }
        if (data == null) return false;

        _goods.SetGold(data.gold);
        foreach (var s in data.stats)
        {
            _stat.SetLevel(s.type, s.level);
        }

        _rebirth.Load(data.rebirthPoints, data.rebirthStats);

        for (int i = 0; i < data.weapons.Length && i < WeaponInventory.TotalCount; i++)
        {
            _weapons.SetSlot(i, string.IsNullOrEmpty(data.weapons[i]) ? null : _db.Find(data.weapons[i]));
        }

        _stage.LoadStage(data.stage);
        return true;
    }
}
