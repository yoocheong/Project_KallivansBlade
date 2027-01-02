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
        // 만약 스태미나를 사용할 수 있고, 공격 요청이 있으면 현재 상태를 공격 상태로 변경
        if (_playerContext.StaminaConsumer.CanConsume() && _playerContext.AttackRequest.HasRequest)
        {
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerAttackState);
            return;
        }

        // 만약 스태미나를 사용할 수 있고, 구르기 요청이 있으면 현재 상태를 구르기 상태로 변경
        if (_playerContext.StaminaConsumer.CanConsume() && _playerContext.RollRequest.TryConsumeRollRequest())
        {
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerRollState);
            return;
        }
        // 만약 움직임이 없으면 현재 상태를 Idle로 변경
        if (_playerContext.MoveInput.Move == Vector2.zero)
        {
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerIdleState);
            return;
        }

        // 만약 달리는중이 아니라면 현재 상태를 Move로 변경
        if (!_playerContext.SprintInput.IsSprinting)
        {
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerMoveState);
            return;
        }

        // 스태미나를 쓸 수 없다면 달리기 상태를 잠그고 현재 상태를 Move로 변경
        if (!_playerContext.StaminaConsumer.CanConsume())
        {
            _playerContext.SprintInput.LockSprint();
            _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerMoveState);
            return;
        }

        // 움직일 방향 계산
        Vector3 moveDirection = _playerContext.PlayerLocomotionCalculator.CalculateMoveDirection(_playerContext.MoveInput.Move);
        _playerContext.PlayerLocomotionCalculator.SaveLastMoveDirection(moveDirection);

        // 움직이는 방향으로 회전
        _playerContext.PlayerMotor.RotateTowards(moveDirection);

        // 속도를 달리기 속도까지 점점 가속해서 변경
        Vector3 velocity = _playerContext.PlayerLocomotionCalculator.UpdateVelocity(_playerContext.MovementData.SprintSpeed);
        _playerContext.PlayerMotor.SetHorizontalVelocity(velocity);

        // 초당 소모량을 이번 프레임 시간만큼 소모
        _playerContext.StaminaConsumer.Consume(_playerContext.MovementData.SprintStaminaCostPerSecond * Time.deltaTime);
    }

    public void Exit()
    {
    }

}
