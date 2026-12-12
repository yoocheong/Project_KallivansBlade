using UnityEngine;

public class Player : MonoBehaviour
{
    // === 필드 ===
    [SerializeField] private MovementData _movementData;

    private IMoveInput _moveInput;
    private PlayerMotor _playerMotor;
    private ICameraDirection _cameraDirection;

    private PlayerStateMachine _playerStateMachine = new PlayerStateMachine();
    private PlayerContext _playerContext = new PlayerContext();
    private PlayerLocomotionCalculator _playerLocomotionCalculator;

    private PlayerIdleState _playerIdleState;
    private PlayerMoveState _playerMoveState;

    private PlayerAnimatorBridge _playerAnimatorBridge;

    private IStaminaConsumer _staminaConsumer;

    private void Awake()
    {
        // 함께 사용해서 따로 빼둠
        _playerMotor = GetComponent<PlayerMotor>();

        // 초기화
        InitializeMovement();

        // 애니메이션 초기화
        InitializeAnimation();
    }

    // 초기화 메서드
    private void InitializeMovement()
    {
        _moveInput = GetComponent<IMoveInput>();
        _staminaConsumer = GetComponent<IStaminaConsumer>();

        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            _cameraDirection = mainCamera.GetComponent<ICameraDirection>();
        }
        else
        {
            Debug.LogError("Main Camera not found. Check the MainCamera Tag.", this);
        }

        if (_moveInput == null)
        {
            Debug.LogError("IMoveInput is missing.", this);
            return;
        }

        if (_cameraDirection == null)
        {
            Debug.LogError("ICameraDirection is missing.", this);
            return;
        }

        if (_playerMotor == null)
        {
            Debug.LogError("PlayerMotor is missing.", this);
            return;
        }

        if (_staminaConsumer == null)
        {
            Debug.LogError("IStaminaConsumer is missing", this);
            return;
        }

        if (_movementData == null)
        {
            Debug.LogError("MovementData is not assigned.", this);
            return;
        }

        _playerLocomotionCalculator = new PlayerLocomotionCalculator(_cameraDirection, _movementData);

        _playerContext.Initialize(_moveInput, _cameraDirection, _playerMotor, _movementData, _playerStateMachine, _playerLocomotionCalculator, _staminaConsumer);

        _playerIdleState = new PlayerIdleState(_playerContext);
        _playerMoveState = new PlayerMoveState(_playerContext);
        _playerContext.RegisterStates(_playerIdleState, _playerMoveState);

        _playerStateMachine.ChangeState(_playerIdleState);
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

    private void Update()
    {
        _playerStateMachine.Tick();
    }
}