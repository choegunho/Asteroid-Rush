using UnityEngine;

public class WeaponShooter : MonoBehaviour
{
    [SerializeField] private Transform _firePoint;
    private WeaponInventory _inventory;
    private PlayerStat _stat;
    private Player _player;
    private Transform _target;
    private RebirthStat _rebirthStat;

    private readonly float[] _timers = new float[WeaponInventory.EquipCount];

    private void Awake()
    {
        _inventory = GetComponent<WeaponInventory>();
        _stat = GetComponent<PlayerStat>();
        _player = GetComponent<Player>();
        _rebirthStat = GetComponent<RebirthStat>();
    }

    private void Update()
    {
        bool hasTarget = _player.TryGetAttackTarget(out _target);

        for (int i = 0; i < WeaponInventory.EquipCount; i++)
        {
            var weapon = _inventory.Get(i);
            if (weapon == null) continue;

            _timers[i] -= Time.deltaTime;
            if (_timers[i] > 0f) continue;
            if (!hasTarget) continue;

            Fire(weapon);
            _timers[i] = 1f / Mathf.Max(weapon.attackSpeed * _stat.AttackSpeed * _rebirthStat.GetMultiplier(StatType.AttackSpeed), 0.1f);
        }
    }

    public void Fire(Weapon weapon)
    {
        float damage = (weapon.damage + _stat.AttackPower) * _rebirthStat.GetMultiplier(StatType.AttackPower); ;
        ProjectilePoolManager.Instance.Spawn(weapon.projectileType, _firePoint.position, GetDirection(), damage);
    }

    private Vector2 GetDirection()
    {
        return ((Vector2)_target.position - (Vector2)_firePoint.position).normalized;
    }
}
