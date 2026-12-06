using UnityEngine;

// 입력과 카메라 방향으로 이동 방향과 속도를 결정하는 클래스
public class PlayerLocomotion : MonoBehaviour
{
    // === 필드 ===
    private IMoveInput _moveInput;
    private ICameraDirection _cameraDirection;
    private PlayerMotor _playerMotor;
    private MovementData _movementData;
    private float _currentSpeed;
    private Vector3 _lastMoveDirection;

    // 초기화 메서드 (Player에서 IMoveInput, ICameraDirection, PlayerMotor, MovementData 참조 설정)
    public void Initialize(IMoveInput moveInput, ICameraDirection cameraDirection, PlayerMotor playerMotor, MovementData movementData)
    {
        _moveInput = moveInput;
        _cameraDirection = cameraDirection;
        _playerMotor = playerMotor;
        _movementData = movementData;
    }

    private void Update()
    {
        Vector2 moveInputValue = _moveInput.Move;

        // 카메라 기준 이동방향 계산 후 저장
        Vector3 moveDirection = CalculateMoveDirection(moveInputValue);

        // 입력이 있을 때만 방향 저장 및 회전
        if (moveInputValue != Vector2.zero)
        {
            _lastMoveDirection = moveDirection;

            _playerMotor.RotateTowards(moveDirection);
        }

        // 입력에 따른 목표 속도 저장
        float targetSpeed = GetTargetSpeed(moveInputValue);

        // 가감속 적용해 PlayerMotor에 결과 전달
        ApplyMovement(targetSpeed);
    }

    // 카메라 기준 이동방향 계산후 반환하는 메서드
    private Vector3 CalculateMoveDirection(Vector2 moveInputValue)
    {
        Vector3 moveDirection = _cameraDirection.HorizontalForward * moveInputValue.y + _cameraDirection.HorizontalRight * moveInputValue.x;

        // 대각선 이동 빨라지지 않도록 벡터 정규화
        if (moveDirection.magnitude > 1)
        {
            moveDirection.Normalize();
        }

        return moveDirection;
    }

    // 입력 여부에 따라 목표 속도 반환하는 메서드
    private float GetTargetSpeed(Vector2 moveInputValue)
    {
        float targetSpeed;

        if (moveInputValue != Vector2.zero)
        {
            targetSpeed = _movementData.WalkSpeed;
        }
        else
        {
            targetSpeed = 0;
        }

        return targetSpeed;
    }

    // 목표 속도까지 가감속해서 그 결과를 PlayerMotor에 전달하는 메서드
    private void ApplyMovement(float targetSpeed)
    {
        _currentSpeed = Mathf.MoveTowards(_currentSpeed, targetSpeed, _movementData.Acceleration * Time.deltaTime);

        _playerMotor.SetHorizontalVelocity(_lastMoveDirection * _currentSpeed);
    }
}
