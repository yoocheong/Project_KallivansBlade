using UnityEngine;

public class PlayerRollState : IPlayerState
{
    public PlayerRollState(PlayerContext playerContext)
    {
        _playerContext = playerContext;
    }

    private readonly PlayerContext _playerContext;
    private Vector3 _rollDirection;
    private float _elapsedTime;
    private float _currentRollSpeed;
    private bool _isBackstep;
    private bool _isInvincibleApplied;

    public void Enter()
    {
        BeginRoll();
    }

    public void Tick()
    {
        _elapsedTime += Time.deltaTime;
        float progress = Mathf.Clamp01(_elapsedTime / GetDuration());
        UpdateInvincibility(progress);

        _currentRollSpeed = GetSpeed(progress);
        _playerContext.PlayerMotor.SetHorizontalVelocity(_rollDirection * _currentRollSpeed);

        if (progress >= _playerContext.RollData.CancelStartRatio && _playerContext.StaminaConsumer.CanConsume() && _playerContext.RollRequest.TryConsumeRollRequest())
        {
            BeginRoll();
            return;
        }

        if (_elapsedTime >= GetDuration())
        {
            if (_playerContext.MoveInput.Move == Vector2.zero)
            {
                _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerIdleState);
            }
            else
            {
                _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerMoveState);
            }

            return;
        }
    }

    public void Exit()
    {
        EndInvincibility();
        _playerContext.PlayerLocomotionCalculator.SaveLastMoveDirection(_rollDirection);
        _playerContext.PlayerLocomotionCalculator.SetCurrentSpeed(_currentRollSpeed);
    }

    private void BeginRoll()
    {
        EndInvincibility();
        _playerContext.StaminaConsumer.Consume(_playerContext.RollData.StaminaCost);

        if (_playerContext.MoveInput.Move == Vector2.zero)
        {
            _rollDirection = -_playerContext.PlayerMotor.Forward;
            _playerContext.PlayerActionAnimator.PlayBackstep();
            _isBackstep = true;
        }
        else 
        {
            _rollDirection = _playerContext.PlayerLocomotionCalculator.CalculateMoveDirection(_playerContext.MoveInput.Move);
            _rollDirection.Normalize();
            _isBackstep = false;
        }

        if (!_isBackstep)
        {
            _playerContext.PlayerMotor.SnapRotation(_rollDirection);
        }

        _elapsedTime = 0f;

        if (!_isBackstep)
        {
            _playerContext.PlayerActionAnimator.PlayRoll();
        }
    }

    private void UpdateInvincibility(float progress)
    {
        if (_playerContext.RollData.InvincibleStartRatio <= progress && progress < _playerContext.RollData.InvincibleEndRatio && !_isInvincibleApplied)
        {
            _playerContext.Invincibility.AddReason(InvincibleReason.Roll);
            _isInvincibleApplied = true;
        }

        if ((_playerContext.RollData.InvincibleStartRatio > progress || progress >= _playerContext.RollData.InvincibleEndRatio) && _isInvincibleApplied)
        {
            EndInvincibility();
        }
    }

    private void EndInvincibility()
    {
        if (!_isInvincibleApplied)
        {
            return;
        }

        _playerContext.Invincibility.RemoveReason(InvincibleReason.Roll);
        _isInvincibleApplied = false;
    }

    private float GetDuration()
    {
        if (_isBackstep)
        {
            return _playerContext.RollData.BackstepDuration;
        }
        else
        {
            return _playerContext.RollData.RollDuration;
        }
    }

    private float GetSpeed(float progress)
    {
        if (_isBackstep)
        {
            return _playerContext.RollData.BackstepSpeed * _playerContext.RollData.BackstepSpeedCurve.Evaluate(progress);
        }
        else
        {
            return _playerContext.RollData.RollSpeed * _playerContext.RollData.RollSpeedCurve.Evaluate(progress);
        }
    }
}
