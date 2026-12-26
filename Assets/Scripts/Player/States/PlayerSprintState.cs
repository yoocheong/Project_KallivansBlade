using UnityEngine;

public class PlayerSprintState : IPlayerState
{
    // === 필드 ===
    private readonly PlayerContext _playerContext;


    // === 생성자 ===
    public PlayerSprintState( PlayerContext playerContext )
    {
        _playerContext = playerContext;
    }

    public void Enter()
    {
    }

    public void Tick()
    {
        if (_playerContext.StaminaConsumer.CanConsume() && _playerContext.AttackRequest.HasRequest)
        {
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerAttackState);
            return;
        }

        if (_playerContext.StaminaConsumer.CanConsume() && _playerContext.RollRequest.TryConsumeRollRequest())
        {
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerRollState);
            return;
        }

        if (_playerContext.MoveInput.Move == Vector2.zero)
        {
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerIdleState);
            return;
        }

        if (!_playerContext.SprintInput.IsSprinting)
        {
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerMoveState);
            return;
        }

        if (!_playerContext.StaminaConsumer.CanConsume())
        {
            _playerContext.SprintInput.LockSprint();
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerMoveState);
            return;
        }

        Vector3 moveDirection = _playerContext.PlayerLocomotionCalculator.CalculateMoveDirection(_playerContext.MoveInput.Move);
        _playerContext.PlayerLocomotionCalculator.SaveLastMoveDirection(moveDirection);

        _playerContext.PlayerMotor.RotateTowards(moveDirection);

        Vector3 velocity = _playerContext.PlayerLocomotionCalculator.UpdateVelocity(_playerContext.MovementData.SprintSpeed);
        _playerContext.PlayerMotor.SetHorizontalVelocity(velocity);

        _playerContext.StaminaConsumer.Consume(_playerContext.MovementData.SprintStaminaCostPerSecond * Time.deltaTime);
    }

    public void Exit()
    {
    }

}
