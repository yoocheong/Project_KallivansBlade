using System;
using UnityEngine;

public class DodgeSprintInterpreter : MonoBehaviour, ISprintInput, IRollRequest
{
    [SerializeField] private DodgeSprintData _dodgeSprintData;
    private ICombatInput _combatInput;
    private float _pressStartTime;
    private float _rollRequestTime = float.NegativeInfinity;
    private bool _isPressing;
    private bool _isSprintLocked;

    public bool IsSprinting => _isPressing && Time.time - _pressStartTime >= _dodgeSprintData.HoldThreshold && !_isSprintLocked;

    private void Awake()
    {
        _combatInput = GetComponent<ICombatInput>();

        if (_dodgeSprintData == null)
        {
            Debug.LogError("DodgeSprintData is not assigned.", this);
            enabled = false;
        }

        if (_combatInput == null)
        {
            Debug.LogError("ICombatInput is missing.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        _combatInput.DodgePressed += OnDodgePressed;
        _combatInput.DodgeReleased += OnDodgeReleased;
    }

    private void OnDisable()
    {
        _isPressing = false;
        _isSprintLocked = false;
        _rollRequestTime = float.NegativeInfinity;

        if (_combatInput != null)
        {
            _combatInput.DodgePressed -= OnDodgePressed;
            _combatInput.DodgeReleased -= OnDodgeReleased;
        }
    }

    public void LockSprint()
    {
        _isSprintLocked = true;
    }

    public bool TryConsumeRollRequest()
    {
        if (Time.time - _rollRequestTime < _dodgeSprintData.RollBufferTime)
        {
            _rollRequestTime = float.NegativeInfinity;
            return true;
        }

        return false;
    }

    private void OnDodgePressed()
    {
        _isPressing = true;
        _pressStartTime = Time.time;
        _isSprintLocked = false;
    }

    private void OnDodgeReleased()
    {
        if (_isPressing == false)
        {
            return;
        }

        if (Time.time - _pressStartTime < _dodgeSprintData.HoldThreshold)
        {
            _rollRequestTime = Time.time;
        }
        _isPressing = false;
    }
}
