using System;
using UnityEngine;

public class HasHealth : MonoBehaviour
{
    [SerializeField]
    protected int _maxHp = 100;
    public int MaxHp => _maxHp;

    [SerializeField]
    protected float _currentHp;
    public float CurrentHp
    {
        get => _currentHp;
        set
        {
            float clampedValue = Mathf.Clamp(value, 0, _maxHp);

            if (!Mathf.Approximately(_currentHp, clampedValue))
            {
                _currentHp = clampedValue;
                OnHealthChanged?.Invoke(_currentHp, _maxHp);

                if (_currentHp <= 0)
                {
                    OnDeath?.Invoke();
                }
            }
        }
    }

    public event Action<float, float> OnHealthChanged;
    public event Action OnDeath;

    public virtual void TakeDamage(int dmg = 1) => CurrentHp -= dmg;

    public void ResetHealth()
    {
        _currentHp = _maxHp;
        OnHealthChanged?.Invoke(_currentHp, _maxHp);
    }
}