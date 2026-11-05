using UnityEngine;
using TMPro;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _healthText;

    [SerializeField]
    private HasHealth _playerHealth;

    private void Start() => BindHealthEvents();

    private void OnEnable()
    {
        BindHealthEvents();
        RefreshUI();
    }

    private void OnDisable() => UnbindHealthEvents();

    private void BindHealthEvents()
    {
        if (_playerHealth != null)
        {
            _playerHealth.OnHealthChanged -= UpdateHealthVisual;
            _playerHealth.OnHealthChanged += UpdateHealthVisual;
            RefreshUI();
        }
    }

    private void UnbindHealthEvents()
    {
        if (_playerHealth != null)
        {
            _playerHealth.OnHealthChanged -= UpdateHealthVisual;
        }
    }

    public void RefreshUI()
    {
        if (_playerHealth == null) return;
        UpdateHealthVisual(_playerHealth.CurrentHp, _playerHealth.MaxHp);
    }

    private void UpdateHealthVisual(float curHp, float _)
    {
        if (_healthText != null)
        {
            _healthText.text = $"{Mathf.CeilToInt(curHp)}";
        }
    }
}