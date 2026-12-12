using System;
using UnityEngine;

public class PlayerStamina : MonoBehaviour, IStaminaConsumer, IStaminaNotifier
{
    // === 필드 ===
    [SerializeField] private StaminaData _staminaData;
    private float _currentStamina;
    private float _lastUseStaminaTime;

    public float CurrentStamina => _currentStamina;
    public float MaxStamina => _staminaData.MaxStamina;

    public event Action<float, float> StaminaChanged;

    private void Awake()
    {
        if (_staminaData == null)
        {
            Debug.LogError("StaminaData is not assigned.", this);
            this.enabled = false;
            return;
        }

        _currentStamina = _staminaData.MaxStamina;
    }

    private void Update()
    {
        RecoverStamina();
    }

    // 스태미나 회복 메서드
    private void RecoverStamina()
    {
        if (_currentStamina >= _staminaData.MaxStamina)
        {
            return;
        }

        if (Time.time - _lastUseStaminaTime > _staminaData.RecoveryDelay)
        {
            _currentStamina = Mathf.Min(_currentStamina += _staminaData.RecoveryPerSecondStamina * Time.deltaTime, _staminaData.MaxStamina);
            StaminaChanged?.Invoke(_currentStamina, _staminaData.MaxStamina);
        }
    }

    // 스태미나 소모 할 수 있나 확인하는 메서드
    public bool CanConsume()
    {
        // 조작감을 위해 스태미나가 부족해도 0보다 크면 사용 할 수 있게 만듬
        if (_currentStamina > 0)
        {
            return true;
        }

        return false;
    }

    // 스태미나 소모 메서드
    public void Consume(float amount)
    {
        if (CanConsume())
        {
            _currentStamina = Mathf.Max(_currentStamina -= amount, 0);
            _lastUseStaminaTime = Time.time;
            StaminaChanged?.Invoke(_currentStamina, _staminaData.MaxStamina);
        }
    }
}
