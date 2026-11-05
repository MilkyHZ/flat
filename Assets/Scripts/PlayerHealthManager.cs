using UnityEngine;
using System;

public class PlayerHealthManager : Singleton<PlayerHealthManager>
{
    public event Action OnPlayerDamaged;

    [SerializeField]
    private HasHealth _health;
    [SerializeField]
    private ItemSpawner _spawner;

    private PlayerController _playerController;

    protected override void OnAwake()
    {
        _playerController = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        if (_health != null)
        {
            _health.OnDeath += HandleDeath;
        }
    }

    private void OnDisable()
    {
        if (_health != null)
        {
            _health.OnDeath -= HandleDeath;
        }
    }

    private void Start()
    {
        if (_health != null)
        {
            _health.ResetHealth();
        }

        if (_spawner == null)
        {
            _spawner = FindFirstObjectByType<ItemSpawner>();
        }
    }

    public void DamagePlayer(int amount)
    {
        if (_health != null)
        {
            _health.TakeDamage(amount);
            OnPlayerDamaged?.Invoke();

            if (CameraShaker.I != null)
            {
                CameraShaker.I.Shake(0.25f, 0.4f);
            }

            if (_spawner != null)
            {
                _spawner.ApplyImpactSlowdown(0.25f);
            }
        }
    }

    public void HealPlayer(float amount)
    {
        if (_health != null && _health.CurrentHp < _health.MaxHp)
        {
            _health.CurrentHp += amount;
        }
    }

    private void HandleDeath()
    {
        if (GameManager.I != null)
        {
            GameManager.I.ResetGame();
        }

        if (_playerController != null)
        {
            _playerController.Respawn();
        }

        if (_health != null)
        {
            _health.ResetHealth();
        }
    }
}