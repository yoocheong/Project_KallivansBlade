using UnityEngine;

public class PlayerRollState : IPlayerState
{
    // === 필드 ===
    private readonly PlayerContext _playerContext;
    private Vector3 _rollDirection;
    private float _elapsedTime;
    private float _currentRollSpeed;
    private bool _isBackstep;
    private bool _isInvincibleApplied;

    // === 생성자 ===
    public PlayerRollState(PlayerContext playerContext)
    {
        _playerContext = playerContext;
    }

    // 상태 진입시 호출되는 메서드
    public void Enter()
    {
        BeginRoll();
    }

    // 매 프레임 호출되는 메서드
    public void Tick()
    {
        _elapsedTime += Time.deltaTime;
        // 구르기 진행도
        float progress = Mathf.Clamp01(_elapsedTime / GetDuration());
        UpdateInvincibility(progress);

        // 구르기 아니면 백스텝 속도
        _currentRollSpeed = GetSpeed(progress);
        _playerContext.PlayerMotor.SetHorizontalVelocity(_rollDirection * _currentRollSpeed);

        // 진행도가 캔슬 가능 지점 이상이고 스태미나 사용할 수 있는 상태이고 구르기 요청이 있으면 실행
        if (progress >= _playerContext.RollData.CancelStartRatio && _playerContext.StaminaConsumer.CanConsume() && _playerContext.RollRequest.TryConsumeRollRequest())
        {
            BeginRoll();
            return;
        }

        // 경과 시간이 구르기 또는 백스텝 지속 시간 이상이면 실행
        if (_elapsedTime >= GetDuration())
        {
            // 움직임이 없으면 Idle 상태로 변경
            if (_playerContext.MoveInput.Move == Vector2.zero)
            {
                _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerIdleState);
            }
            else   // 움직임이 있으면 Move 상태로 변경
            {
                _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerMoveState);
            }

            return;
        }
    }

    // 상태 끝날시 호출되는 메서드
    public void Exit()
    {
        EndInvincibility();
        _playerContext.PlayerLocomotionCalculator.SaveLastMoveDirection(_rollDirection);
        _playerContext.PlayerLocomotionCalculator.SetCurrentSpeed(_currentRollSpeed);
    }

    // 구르기나 백스텝 실행하는 메서드
    private void BeginRoll()
    {
        EndInvincibility();
        _playerContext.StaminaConsumer.Consume(_playerContext.RollData.StaminaCost);

        // 움직임이 없으면 백스텝 실행
        if (_playerContext.MoveInput.Move == Vector2.zero)
        {
            _rollDirection = -_playerContext.PlayerMotor.Forward;
            _playerContext.DodgeAnimator.PlayBackstep();
            _isBackstep = true;
        }
        else    // 움직임이 있으면 실행
        {
            _rollDirection = _playerContext.PlayerLocomotionCalculator.CalculateMoveDirection(_playerContext.MoveInput.Move);
            _rollDirection.Normalize();
            _isBackstep = false;
        }

        // 구르기면 실행
        if (!_isBackstep)
        {
            // 구르기 방향으로 회전
            _playerContext.PlayerMotor.SnapRotation(_rollDirection);
        }

        // 구르기면 실행
        if (!_isBackstep)
        {
            _playerContext.DodgeAnimator.PlayRoll();
        }

        // 경과 시간 초기화
        _elapsedTime = 0f;
    }

    // 무적 상태 변경 메서드
    private void UpdateInvincibility(float progress)
    {
        // 진행도가 무적 시작 지점 이상이고, 진행도가 무적 끝 지점 미만이고, 무적이 꺼져 있으면 실행
        if (_playerContext.RollData.InvincibleStartRatio <= progress && progress < _playerContext.RollData.InvincibleEndRatio && !_isInvincibleApplied)
        {
            _playerContext.Invincibility.AddReason(InvincibleReason.Roll);
            _isInvincibleApplied = true;
        }

        // 진행도가 무적 시작 지점 미만이거나 진행도가 무적 끝 지점 이상이고 무적이 켜져있으면 실행
        if ((_playerContext.RollData.InvincibleStartRatio > progress || progress >= _playerContext.RollData.InvincibleEndRatio) && _isInvincibleApplied)
        {
            EndInvincibility();
        }
    }

    // 무적 상태 끄는 메서드
    private void EndInvincibility()
    {
        if (!_isInvincibleApplied)
        {
            return;
        }

        _playerContext.Invincibility.RemoveReason(InvincibleReason.Roll);
        _isInvincibleApplied = false;
    }

    // 구르기, 백 스텝 지속 시간 반환 메서드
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

    // 구르기, 백 스텝 속도 반환 메서드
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
