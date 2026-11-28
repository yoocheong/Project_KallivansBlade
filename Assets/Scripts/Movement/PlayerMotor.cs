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

    public Vector3 Velocity => _horizontalVelocity;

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
        
    }
}
