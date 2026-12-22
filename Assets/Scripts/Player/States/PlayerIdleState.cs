using UnityEngine;

public class PlayerIdleState : IPlayerState
{
    // === 필드 ===
    private PlayerContext _playerContext;

    // === 생성자 ===
    public PlayerIdleState(PlayerContext playerContext)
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

        Vector3 velocity = _playerContext.PlayerLocomotionCalculator.UpdateVelocity(0f);
        _playerContext.PlayerMotor.SetHorizontalVelocity(velocity);

        if (_playerContext.MoveInput.Move != Vector2.zero)
        {
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerMoveState);
            return;
        }
    }

    public void Exit()
    {
    }
}
