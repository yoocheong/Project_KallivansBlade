using UnityEngine;

public class PlayerLocomotion : MonoBehaviour
{
    private IMoveInput _moveInput;
    private ICameraDirection _cameraDirection;
    private PlayerMotor _playerMotor;
    private MovementData _movementData;
    private float _currentSpeed;
    private Vector3 _lastMoveDirection;

    private void Update()
    {
        Vector2 moveInput = _moveInput.Move;
        Vector3 moveDirection = _cameraDirection.HorizontalFront * moveInput.y + _cameraDirection.HorizontalRight * moveInput.x;

        if (moveDirection.magnitude > 1)
        {
            moveDirection.Normalize();
        }

        float targetSpeed;

        if (moveInput != Vector2.zero)
        {
            _lastMoveDirection = moveDirection;

            targetSpeed = _movementData.WalkSpeed;
            _playerMotor.RotateTowards(moveDirection);
        }
        else
        {
            targetSpeed = 0;
        }

        _currentSpeed =  Mathf.MoveTowards(_currentSpeed, targetSpeed, _movementData.Acceleration * Time.deltaTime);

        _playerMotor.Move(_lastMoveDirection * _currentSpeed);

    }

    public void Initialize(IMoveInput moveInput, ICameraDirection cameraDirection, PlayerMotor playerMotor, MovementData movementData)
    {
        _moveInput = moveInput;
        _cameraDirection = cameraDirection;
        _playerMotor = playerMotor;
        _movementData = movementData;
    }
}
