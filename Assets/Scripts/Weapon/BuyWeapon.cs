using UnityEngine;

public class BuyWeapon : MonoBehaviour
{
    [SerializeField] private WeaponInventory _inventory;
    [SerializeField] private WeaponDatabase _db;
    [SerializeField] private PlayerGoods _goods;
    [SerializeField] private int _cost = 150;

    public void Buy()
    {
        if (!_inventory.HasEmptySlot()) return;
        if (!_goods.TrySpend(_cost)) return;

        _inventory.TryAdd(_db.GetRandom(Quality.Common));
    }
}
