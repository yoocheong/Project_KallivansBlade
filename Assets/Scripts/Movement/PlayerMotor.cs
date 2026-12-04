using UnityEngine;

[RequireComponent (typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour
{
    // isGrounded 오류 방지 필드
    private const float GroundedVerticalVelocity = -2f;

    [SerializeField] private MovementData _movementData;

    private CharacterController _characterController;

    // 수평 속도
    private Vector3 _horizontalVelocity;

    // 중력 속도
    private float _verticalVelocity;

    public Vector3 HorizontalVelocity => _horizontalVelocity;

    public bool IsGrounded => _characterController.isGrounded;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    public void Move(Vector3 velocity)
    {
        _horizontalVelocity = velocity;
    }

    public void RotateTowards(Vector3 direction)
    {
        direction.y = 0;

        if (direction.sqrMagnitude < 0.0001f)
        {
            return;
        }

        float rotationStep = _movementData.RotationSpeed * Time.deltaTime;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, targetRotation, rotationStep);

    }

    private void ApplyGravity()
    {
        if(IsGrounded && _verticalVelocity < 0)
        {
            _verticalVelocity = GroundedVerticalVelocity;
        }
        else
        {
            _verticalVelocity += _movementData.Gravity * Time.deltaTime;
        }
    }

    private void Update()
    {
        ApplyGravity();

        Vector3 finalSpeed = _horizontalVelocity + Vector3.up * _verticalVelocity;

        _characterController.Move(finalSpeed * Time.deltaTime);
    }
}
