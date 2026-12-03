using UnityEngine;
using UnityEngine.UI;

public class WeaponUI : MonoBehaviour
{
    [SerializeField] private WeaponInventory _inventory;
    [SerializeField] private WeaponSlotUI[] _slots;
    [SerializeField] private Image _dragicon;

    void Start()
    {
        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i].Init(i, _inventory, _dragicon);
        }
    }
}
