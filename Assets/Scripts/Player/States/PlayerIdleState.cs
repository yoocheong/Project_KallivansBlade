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
        if (_playerContext.StaminaConsumer.CanConsume() && _playerContext.AttackRequest.HasRequest)
        {
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerAttackState);
            return;
        }

        // 스태미나를 사용할 수 있고, 구르기 요청이 참이라면 현재 상태를 구르기 상태로 변경한다.
        if (_playerContext.StaminaConsumer.CanConsume() && _playerContext.RollRequest.TryConsumeRollRequest())
        {
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerRollState);
            return;
        }

        Vector3 velocity = _playerContext.PlayerLocomotionCalculator.UpdateVelocity(0f);
        _playerContext.PlayerMotor.SetHorizontalVelocity(velocity);

        // 이동 입력이 있으면 현재 상태를 무브 상태로 변경한다.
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
