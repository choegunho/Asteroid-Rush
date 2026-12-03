using UnityEditor;
using UnityEngine;
using UnityEngine.Pool;

public class GoldChangeUIPool : MonoBehaviour
{
    [SerializeField] private GoldChangeUI _prefab;
    [SerializeField] private Transform _parent;

    private ObjectPool<GoldChangeUI> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<GoldChangeUI>(
            Create,
            actionOnGet: ui => ui.gameObject.SetActive(true),
            actionOnRelease: ui => ui.gameObject.SetActive(false),
            actionOnDestroy: ui => Destroy(ui.gameObject)
        );
    }

    private GoldChangeUI Create()
    {
        GoldChangeUI ui = Instantiate(_prefab, _parent);
        ui.Initialize(this);
        return ui;
    }

    public void ShowGoldChange(int amount)
    {
        GoldChangeUI ui = _pool.Get();
        ui.Show(amount);
    }

    public void Release(GoldChangeUI ui)
    {
        _pool.Release(ui);
    }
}
