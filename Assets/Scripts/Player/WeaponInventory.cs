using System;
using UnityEngine;

public class WeaponInventory : MonoBehaviour
{
    public const int EquipCount = 2;
    public const int InventoryCount = 4;
    public const int TotalCount = InventoryCount + EquipCount;

    [SerializeField] private WeaponDatabase _db;
    [SerializeField] private Weapon _startingWeapon;
    private Weapon[] _slots;

    public event Action<int> OnSlotChanged;
    public event Action OnEquippedChanged;

    private void Awake()
    {
        _slots = new Weapon[TotalCount];
        _db.Build();
    }

    public Weapon Get(int index) => _slots[index];
    public bool IsEquipSlot(int index) => index < EquipCount;

    public bool HasEmptySlot()
    {
        for (int i = EquipCount; i < TotalCount; i++)
        {
            if (_slots[i] == null) return true;
        }

        return false;
    }

    public bool HasAnyWeapon()
    {
        foreach (var weapon in _slots)
        {
            if (weapon != null)
                return true;
        }

        return false;
    }

    private int EquippedCount()
    {
        int count = 0;
        for (int i = 0; i < EquipCount; i++)
            if (_slots[i] != null) count++;
        return count;
    }

    public bool TryAdd(Weapon weapon)
    {
        for (int i = EquipCount; i < TotalCount; i++)
        {
            if (_slots[i] != null) continue;
            Set(i, weapon);
            return true;
        }

        return false;
    }

    public bool TryMoveOrMerge(int from, int to)
    {
        if (from == to) return false;
        var a = _slots[from];
        var b = _slots[to];
        if (a == null) return false;

        bool isMove = b == null;
        bool isMerge = b != null && a.Quality == b.Quality && _db.HasNext(a.Quality);

        if ((isMove || isMerge) && IsEquipSlot(from) && !IsEquipSlot(to) && EquippedCount() <= 1) return false;

        if (isMove)
        {
            Set(to, a);
            Set(from, null);
        }
        else if (isMerge)
        {
            Set(to, _db.GetRandom(a.Quality + 1));
            Set(from, null);
        }
        else
        {
            Set(from, b);
            Set(to, a);
        }
        return true;
    }

    private void Set(int index, Weapon weapon)
    {
        _slots[index] = weapon;
        OnSlotChanged?.Invoke(index);
        if (IsEquipSlot(index)) OnEquippedChanged?.Invoke();
    }

    public void ResetWeapon()
    {
        for (int i = 0; i < TotalCount; i++) Set(i, null);
        Set(0, _startingWeapon);
    }

    public void SetSlot(int index, Weapon weapon) => Set(index, weapon);
}
