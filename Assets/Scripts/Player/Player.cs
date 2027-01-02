using UnityEngine;

public class Player : MonoBehaviour
{
    // === 필드 ===
    [SerializeField] private MovementData _movementData;
    [SerializeField] private RollData _rollData;
    [SerializeField] private AttackData _attackData;

    private IMoveInput _moveInput;
    private PlayerMotor _playerMotor;
    private ICameraDirection _cameraDirection;

    private PlayerStateMachine _playerStateMachine = new PlayerStateMachine();
    private PlayerContext _playerContext = new PlayerContext();
    private PlayerLocomotionCalculator _playerLocomotionCalculator;

    private IAttackRequest _attackRequest;

    private PlayerIdleState _playerIdleState;
    private PlayerMoveState _playerMoveState;
    private PlayerSprintState _playerSprintState;
    private PlayerRollState _playerRollState;
    private PlayerAttackState _playerAttackState;

    private PlayerAnimatorBridge _playerAnimatorBridge;
    private IDodgeAnimator _dodgeAnimator;
    private IAttackAnimator _attackAnimator;

    private IStaminaConsumer _staminaConsumer;

    private ISprintInput _sprintInput;
    private IRollRequest _rollRequest;

    private IInvincibility _invincibility;

    private ISwordDamage _swordDamage;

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
        _sprintInput = GetComponent<ISprintInput>();
        _rollRequest = GetComponent<IRollRequest>();
        _invincibility = GetComponent<IInvincibility>();
        _dodgeAnimator = GetComponent<IDodgeAnimator>();
        _attackRequest = GetComponent<IAttackRequest>();
        _attackAnimator = GetComponent<IAttackAnimator>();
        _swordDamage = GetComponent<ISwordDamage>();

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
            Debug.LogError("IStaminaConsumer is missing.", this);
            return;
        }

        if (_movementData == null)
        {
            Debug.LogError("MovementData is not assigned.", this);
            return;
        }

        if (_sprintInput == null)
        {
            Debug.LogError("ISprintInput is missing.", this);
            return;
        }

        if (_rollRequest == null)
        {
            Debug.LogError("IRollRequest is missing.", this);
            return;
        }

        if (_rollData == null)
        {
            Debug.LogError("RollData is not assigned.", this);
            return;
        }

        if (_invincibility == null)
        {
            Debug.LogError("Invincibility is missing.", this);
            return;
        }

        if (_dodgeAnimator == null)
        {
            Debug.LogError("IDodgeAnimator is missing.", this);
            return;
        }

        if (_attackRequest == null)
        {
            Debug.LogError("IAttackRequest is missing.", this);
            return;
        }

        if (_attackData == null)
        {
            Debug.LogError("AttackData is not assigned.", this);
            return;
        }

        if (_attackAnimator == null)
        {
            Debug.LogError("AttackAnimator is missing.", this);
            return;
        }

        if (_swordDamage == null)
        {
            Debug.LogError("ISwordDamage is missing.", this);
            return;
        }

        _playerLocomotionCalculator = new PlayerLocomotionCalculator(_cameraDirection, _movementData);

        _playerContext.Initialize(_moveInput, _cameraDirection, _playerMotor, _movementData, _playerStateMachine, 
            _playerLocomotionCalculator, _staminaConsumer, _sprintInput, _rollRequest, _rollData, _invincibility,
            _dodgeAnimator, _attackRequest, _attackData, _attackAnimator, _swordDamage);

        _playerIdleState = new PlayerIdleState(_playerContext);
        _playerMoveState = new PlayerMoveState(_playerContext);
        _playerSprintState = new PlayerSprintState(_playerContext);
        _playerRollState = new PlayerRollState(_playerContext);
        _playerAttackState = new PlayerAttackState(_playerContext);
        _playerContext.RegisterStates(_playerIdleState, _playerMoveState, _playerSprintState, _playerRollState, _playerAttackState);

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