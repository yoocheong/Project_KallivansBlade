using UnityEngine;

public class PlayerAttackState : IPlayerState
{
    private PlayerContext _playerContext;

    private AttackType _currentAttackType;

    private AttackStepData _currentStep;
    private float _elapsedTime;
    private int _currentComboIndex;

    public PlayerAttackState(PlayerContext playerContext)
    {
        _playerContext = playerContext;
    }

    public void Enter()
    {
        _currentComboIndex = 0;
        BeginStep();
    }

    public void Tick()
    {
        _elapsedTime += Time.deltaTime;
        float progress = Mathf.Clamp01(_elapsedTime / _currentStep._attackDuration);

        if (_playerContext.StaminaConsumer.CanConsume() && progress >= _currentStep._comboStartRatio && _playerContext.AttackRequest.HasRequest)
        {
            ComboAttack();
        }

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
        _playerContext.PlayerLocomotionCalculator.SetCurrentSpeed(0f);
    }

    private void BeginStep()
    {
        _elapsedTime = 0f;

        _playerContext.AttackRequest.TryConsumeAttackRequest(out _currentAttackType);

        if (_currentAttackType == AttackType.heavyAttack)
        {
            _currentComboIndex = -1;
            _currentStep = _playerContext.AttackData.HeavyAttackStep;
            _playerContext.AttackAnimator.PlayHeavyAttack();
        }
        else
        {
            _currentStep = _playerContext.AttackData.LightAttackSteps[_currentComboIndex];
            _playerContext.AttackAnimator.PlayLightAttack(_currentComboIndex);
        }

        _playerContext.StaminaConsumer.Consume(_currentStep._staminaCost);

        float a = CalculateDamage();
        Debug.Log(a);
    }

    private void ComboAttack()
    {
        if (_currentComboIndex == 2)
        {
            return;
        }

        _currentComboIndex++;
        BeginStep();
    }

    public float CalculateDamage()
    {
        float swordDamage = _playerContext.SwordDamage.GetEquippedSwordDamage();
        
        float totalDamage = _currentStep._damageMultiplier * swordDamage;

        return totalDamage;
    }
}
