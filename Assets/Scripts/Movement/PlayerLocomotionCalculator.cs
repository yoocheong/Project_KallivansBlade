using UnityEngine;

public class PlayerLocomotionCalculator
{
    // === 필드 ===
    private ICameraDirection _cameraDirection;
    private MovementData _movementData;
    private Vector3 _lastMoveDirection;
    private float _currentSpeed;

    // === 생성자 ===
    public PlayerLocomotionCalculator(ICameraDirection cameraDirection, MovementData movementData)
    {
        _cameraDirection = cameraDirection;
        _movementData = movementData;
    }

    // 카메라 기준 이동방향 계산후 반환하는 메서드
    public Vector3 CalculateMoveDirection(Vector2 moveInputValue)
    {
        Vector3 moveDirection = _cameraDirection.HorizontalForward * moveInputValue.y + _cameraDirection.HorizontalRight * moveInputValue.x;

        // 대각선 이동 빨라지지 않도록 벡터 정규화
        if (moveDirection.magnitude > 1)
        {
            moveDirection.Normalize();
        }

        return moveDirection;
    }

    // 마지막 이동 방향 저장하는 메서드
    public void SaveLastMoveDirection(Vector3 moveDirection)
    {
        _lastMoveDirection = moveDirection;
    }

    // 가감속해서 이동 방향에 곱해 반환하는 메서드
    public Vector3 UpdateVelocity(float targetSpeed)
    {
        _currentSpeed = Mathf.MoveTowards(_currentSpeed, targetSpeed, _movementData.Acceleration * Time.deltaTime);

        return _lastMoveDirection * _currentSpeed;
    }

    public void SetCurrentSpeed(float speed)
    {
        _currentSpeed = speed;
    }
}
