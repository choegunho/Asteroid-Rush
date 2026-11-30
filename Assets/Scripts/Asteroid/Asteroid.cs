using UnityEngine;

public class Asteroid : MonoBehaviour
{
    private Animator _animator;
    private float _currentHealth;
    private float _maxHealth;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void Initialize(int maxHealth)
    {
        _maxHealth = maxHealth;
        _currentHealth = maxHealth;
    }

    public void GetDamage(float damage)
    {
        _currentHealth -= damage;

        if (_currentHealth <= 0)
        {
            Destroy();
        }
    }

    private void Destroy()
    {
        _animator.SetBool("Destroy", true);

        AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.normalizedTime >= 1f)
        {
            Destroy(this);
        }
    }
}
