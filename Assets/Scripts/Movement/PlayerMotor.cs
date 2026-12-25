using UnityEngine;

// Player 이동, 회전, 중력 처리하고 실제로 적용하는 클래스
[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour
{
    // === 상수 필드 ===
    // 땅에 붙어있게 하는 수직 속도 (isGrounded 판정 안정화)
    private const float GroundedVerticalVelocity = -2f;

    // === 필드 ===
    [SerializeField] private MovementData _movementData;

    private CharacterController _characterController;

    // 수평 속도
    private Vector3 _horizontalVelocity;

    // 수직 속도 (중력)
    private float _verticalVelocity;


    // === 프로퍼티 ===
    public Vector3 HorizontalVelocity => _horizontalVelocity;

    public Vector3 Forward {
        get
        {
            Vector3 forward = transform.forward;
            forward.y = 0;
            forward.Normalize();
            return forward;
        }
    }

    public bool IsGrounded => _characterController.isGrounded;


    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        ApplyGravity();

        MoveCharacter();
    }

    // 수평 속도를 설정하는 메서드 (PlayerLocomotion 에서 설정)
    public void SetHorizontalVelocity(Vector3 horizontalVelocity)
    {
        _horizontalVelocity = horizontalVelocity;
    }

    // 주어진 방향으로 회전하는 메서드
    public void RotateTowards(Vector3 direction)
    {
        direction.y = 0;

        // 방향이 거의 0이면 회전 안함
        if (direction.sqrMagnitude < 0.0001f)
        {
            return;
        }

        // 이번 프레임에 회전할 최대 각도
        float rotationStep = _movementData.RotationSpeed * Time.deltaTime;

        // 목표 방향 회전값 설정
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        // 목표 방향으로 회전 적용
        this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, targetRotation, rotationStep);
    }

    public void SnapRotation(Vector3 direction)
    {
        direction.y = 0;

        if (direction.sqrMagnitude < 0.0001f)
        {
            return;
        }

        transform.rotation = Quaternion.LookRotation(direction);
    }

    // 중력 설정 메서드
    private void ApplyGravity()
    {
        // 땅에 있으면 중력 GroundedVerticalVelocity 로 고정
        if (IsGrounded && _verticalVelocity < 0)
        {
            _verticalVelocity = GroundedVerticalVelocity;
        }
        // 그 외에는 중력 누적
        else
        {
            _verticalVelocity += _movementData.Gravity * Time.deltaTime;
        }
    }

    // 수평, 수직 속도를 합쳐 Player를 실제 이동하는 메서드
    private void MoveCharacter()
    {
        Vector3 finalVelocity = _horizontalVelocity + Vector3.up * _verticalVelocity;

        _characterController.Move(finalVelocity * Time.deltaTime);
    }
}