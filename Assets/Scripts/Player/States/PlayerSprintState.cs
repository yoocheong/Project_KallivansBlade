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
        if (_playerContext.MoveInput.Move == Vector2.zero)
        {
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerIdleState);
            return;
        }

        // 구르기 넣을 자리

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
