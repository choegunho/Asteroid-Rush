using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private StageManager _stage;
    [SerializeField] private SaveManager _save;
    [SerializeField] private WeaponInventory _weapons;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Application.targetFrameRate = 60;
    }

    private void Start()
    {
        bool isLoaded = _save.Load();

        if (!isLoaded || !_weapons.HasAnyWeapon())
        {
            _weapons.ResetWeapon();
        }

        _stage.StartFirstStage();
    }
}
