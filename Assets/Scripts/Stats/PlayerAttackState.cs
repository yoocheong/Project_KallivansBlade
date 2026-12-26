using UnityEngine;

public class PlayerAttackState : IPlayerState
{
    private PlayerContext _playerContext;

    private AttackType _currentAttackType;

    private AttackStepData _currentStep;
    private float _elapsedTime;

    public PlayerAttackState(PlayerContext playerContext)
    {
        _playerContext = playerContext;
    }

    public void Enter()
    {
        Debug.Log("공격 시작");
        BeginStep();
    }

    public void Tick()
    {
        _elapsedTime += Time.deltaTime;
        
        _playerContext.PlayerMotor.SetHorizontalVelocity(_playerContext.PlayerMotor.Forward * _currentStep._stepSpeed);

        if (_elapsedTime >= _currentStep._attackDuration)
        {
            if (_playerContext.MoveInput.Move == Vector2.zero)
            {
                _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerIdleState);
            }
            else
            {
                _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerMoveState);
            }
        }
    }

    public void Exit()
    {
        Debug.Log("공격 끝");
        _playerContext.PlayerLocomotionCalculator.SetCurrentSpeed(0f);
    }

    private void BeginStep()
    {
        _elapsedTime = 0f;

        _playerContext.AttackRequest.TryConsumeAttackRequest(out _currentAttackType);

        if (_currentAttackType == AttackType.heavyAttack)
        {
            _currentStep = _playerContext.AttackData.HeavyAttackStep;
        }
        else
        {
            _currentStep = _playerContext.AttackData.LightAttackSteps[0];
        }

        _playerContext.StaminaConsumer.Consume(_currentStep._staminaCost);
    }
}
