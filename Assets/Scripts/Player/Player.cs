using UnityEngine;

public class Player : MonoBehaviour
{
    // === 필드 ===
    [SerializeField] private MovementData _movementData;

    private IMoveInput _moveInput;
    private PlayerMotor _playerMotor;
    private PlayerLocomotion _playerLocomotion;
    private ICameraDirection _cameraDirection;

    private PlayerAnimatorBridge _playerAnimatorBridge;

    private void Awake()
    {
        // 이동, 애니메이션에서 함께 사용해서 따로 빼둠
        _playerMotor = GetComponent<PlayerMotor>();

        // 이동 초기화
        InitializeMovement();

        // 애니메이션 초기화
        InitializeAnimation();
    }

    // 이동 초기화 메서드
    private void InitializeMovement()
    {
        _moveInput = GetComponent<IMoveInput>();
        _playerLocomotion = GetComponent<PlayerLocomotion>();

        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            _cameraDirection = mainCamera.GetComponent<ICameraDirection>();
        }
        else
        {
            Debug.LogError("Main Camera not found. Check the MainCamera Tag.", this);
        }

        if (_playerLocomotion == null)
        {
            Debug.LogError("PlayerLocomotion is missing.", this);
            return;
        }

        if (_moveInput == null)
        {
            Debug.LogError("IMoveInput is missing.", this);
            _playerLocomotion.enabled = false;
            return;
        }

        if (_cameraDirection == null)
        {
            Debug.LogError("ICameraDirection is missing.", this);
            _playerLocomotion.enabled = false;
            return;
        }

        if (_playerMotor == null)
        {
            Debug.LogError("PlayerMotor is missing.", this);
            _playerLocomotion.enabled = false;
            return;
        }

        if (_movementData == null)
        {
            Debug.LogError("MovementData is not assigned.", this);
            _playerLocomotion.enabled = false;
            return;
        }

        _playerLocomotion.Initialize(_moveInput, _cameraDirection, _playerMotor, _movementData);
    }

    // 애니메이션 초기화 메서드
    private void InitializeAnimation()
    {
        _playerAnimatorBridge = GetComponent<PlayerAnimatorBridge>();

        if (_playerAnimatorBridge == null)
        {
            Debug.LogError("PlayerAnimatorBridge is missing.", this);
            return;
        }

        Animator animator = _playerAnimatorBridge.GetComponentInChildren<Animator>();

        if (animator == null)
        {
            Debug.LogError("Animator is missing.", this);
            _playerAnimatorBridge.enabled = false;
            return;
        }

        if (_playerMotor == null)
        {
            Debug.LogError("PlayerMotor is missing.", this);
            _playerAnimatorBridge.enabled = false;
            return;
        }

        _playerAnimatorBridge.Initialize(animator, _playerMotor);
    }
}