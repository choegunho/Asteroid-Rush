using System;
using UnityEngine;
using UnityEngine.Events;

public class Asteroid : MonoBehaviour
{
    [SerializeField] private Transform _sprite;
    [SerializeField] private GameObject _healthBarUI;
    private CircleCollider2D _collider;
    private Animator _animator;
    private float _currentHealth;
    private float _maxHealth;
    public int Gold { get; private set; }

    private AsteroidPool _pool;
    private bool _isActive;
    public UnityEvent<float, float> OnDamaged;
    public static event Action<int> OnAsteroidExplode;

    public bool IsActive
    {
        get
        {
            return _isActive;
        }
    }

    private void Awake()
    {
        _animator = _sprite.GetComponent<Animator>();
        _collider = GetComponent<CircleCollider2D>();
    }

    public void Initialize(float maxHealth, int gold, AsteroidPool pool)
    {
        _pool = pool;
        _maxHealth = maxHealth;
        Gold = gold;
        _currentHealth = maxHealth;
        _isActive = true;
        _collider.enabled = true;

        _animator.Rebind();
        _animator.Update(0f);

        _sprite.transform.rotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f));
        _healthBarUI.SetActive(true);
        _healthBarUI.GetComponent<RectTransform>().localScale = new Vector3(0f, 0f, 0f);
    }

    public void GetDamage(float damage)
    {
        if (!_isActive) return;

        _healthBarUI.GetComponent<RectTransform>().localScale = new Vector3(0.006f, 0.006f, 0.006f);
        _currentHealth -= damage;
        OnDamaged?.Invoke(_currentHealth, _maxHealth);

        if (_currentHealth <= 0)
        {
            _isActive = false;
            _collider.enabled = false;
            _healthBarUI.SetActive(false);
            OnAsteroidExplode?.Invoke(Gold);
            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        _animator.SetTrigger("Explode");
    }

    public void OnExplodeAnimationEnd()
    {
        _pool.Release(this);
    }
}
