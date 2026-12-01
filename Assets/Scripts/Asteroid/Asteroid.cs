using UnityEngine;
using UnityEngine.Events;

public class Asteroid : MonoBehaviour
{
    [SerializeField] private Transform _sprite;
    [SerializeField] private GameObject _healthBarUI;
    private Animator _animator;
    private float _currentHealth;
    private float _maxHealth;
    private AsteroidPool _pool;
    private bool _isActive;
    public UnityEvent<float, float> OnDamaged;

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
    }

    public void Initialize(float maxHealth, AsteroidPool pool)
    {
        _pool = pool;
        _maxHealth = maxHealth;
        _currentHealth = maxHealth;
        _isActive = true;
        _sprite.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
        _healthBarUI.SetActive(true);
        _healthBarUI.GetComponent<RectTransform>().localScale = new Vector3(0f, 0f, 0f);

        _animator.SetBool("Destroy", false);
    }

    public void GetDamage(float damage)
    {
        _healthBarUI.GetComponent<RectTransform>().localScale = new Vector3(0.006f, 0.006f, 0.006f);
        _currentHealth -= damage;
        OnDamaged?.Invoke(_currentHealth, _maxHealth);

        if (_currentHealth <= 0)
        {
            _isActive = false;
            _healthBarUI.SetActive(false);
            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        _animator.SetBool("Destroy", true);
    }

    public void OnExplodeAnimationEnd()
    {
        _pool.Release(this);
    }
}
