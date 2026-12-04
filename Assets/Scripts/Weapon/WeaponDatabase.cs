using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class WeaponDatabase : ScriptableObject
{
    [SerializeField] private Weapon[] _weapons;
    private Dictionary<Quality, List<Weapon>> _byQuality;

    public void Build()
    {
        _byQuality = new Dictionary<Quality, List<Weapon>>();
        foreach (var weapon in _weapons)
        {
            if (!_byQuality.TryGetValue(weapon.Quality, out var list))
                _byQuality[weapon.Quality] = list = new List<Weapon>();
            list.Add(weapon);
        }
    }

    public Weapon Find(string name) => System.Array.Find(_weapons, w => w.name == name);

    public bool HasNext(Quality q) => _byQuality.ContainsKey(q + 1);

    public Weapon GetRandom(Quality quality)
    {
        var list = _byQuality[quality];
        return list[Random.Range(0, list.Count)];
    }
}
