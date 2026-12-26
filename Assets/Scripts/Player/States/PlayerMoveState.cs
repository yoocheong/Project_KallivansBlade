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

        // 이동 입력이 없으면 현재 상태를 아이들 상태로 변경한다.
        if (_playerContext.MoveInput.Move == Vector2.zero)
        {
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerIdleState);
            return;
        }

        // 달리기가 가능한 상태이고, 스태미나를 사용할 수 있으면 현재 상태를 달리기 상태로 변경한다.
        if (_playerContext.SprintInput.IsSprinting && _playerContext.StaminaConsumer.CanConsume())
        {
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerSprintState);
            return;
        }

        // 이동 방향을 계산해 저장한다.
        Vector3 moveDirection = _playerContext.PlayerLocomotionCalculator.CalculateMoveDirection(_playerContext.MoveInput.Move);
        _playerContext.PlayerLocomotionCalculator.SaveLastMoveDirection(moveDirection);

        // 이동 방향으로 서서히 회전시킨다.
        _playerContext.PlayerMotor.RotateTowards(moveDirection);

        Vector3 velocity = _playerContext.PlayerLocomotionCalculator.UpdateVelocity(_playerContext.MovementData.WalkSpeed);
        _playerContext.PlayerMotor.SetHorizontalVelocity(velocity);
    }

    public void Exit()
    {
    }
}
