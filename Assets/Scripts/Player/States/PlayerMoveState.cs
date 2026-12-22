using UnityEngine;

public class PlayerMoveState : IPlayerState
{
    // === 필드 ===
    private PlayerContext _playerContext;

    // === 생성자 ===
    public PlayerMoveState(PlayerContext playerContext)
    {
        _playerContext = playerContext;
    }

    public void Enter()
    {
    }

    public void Tick()
    {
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

        if(_playerContext.SprintInput.IsSprinting && _playerContext.StaminaConsumer.CanConsume())
        {
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerSprintState);
            return;
        }

        Vector3 moveDirection = _playerContext.PlayerLocomotionCalculator.CalculateMoveDirection(_playerContext.MoveInput.Move);
        _playerContext.PlayerLocomotionCalculator.SaveLastMoveDirection(moveDirection);

        _playerContext.PlayerMotor.RotateTowards(moveDirection);

        Vector3 velocity = _playerContext.PlayerLocomotionCalculator.UpdateVelocity(_playerContext.MovementData.WalkSpeed);
        _playerContext.PlayerMotor.SetHorizontalVelocity(velocity);
    }

    public void Exit()
    {
    }
}
