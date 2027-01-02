public class PlayerContext
{
    // === 프로퍼티 ===
    public IMoveInput MoveInput { get; private set; }
    public ICameraDirection CameraDirection { get; private set; }
    public PlayerMotor PlayerMotor { get; private set; }
    public PlayerStateMachine PlayerStateMachine { get; private set; }
    public PlayerLocomotionCalculator PlayerLocomotionCalculator { get; private set; }

    public MovementData MovementData { get; private set; }
    public RollData RollData { get; private set; }
    public AttackData AttackData { get; private set; }

    public IAttackRequest AttackRequest { get; private set; }

    public IPlayerState PlayerIdleState { get; private set; }
    public IPlayerState PlayerMoveState { get; private set; }
    public IPlayerState PlayerSprintState { get; private set; }
    public IPlayerState PlayerRollState { get; private set; }
    public IPlayerState PlayerAttackState { get; private set; }

    public IStaminaConsumer StaminaConsumer { get; private set; }

    public ISprintInput SprintInput { get; private set; }
    public IRollRequest RollRequest { get; private set; }

    public IInvincibility Invincibility { get; private set; }

    public IDodgeAnimator DodgeAnimator { get; private set; }
    public IAttackAnimator AttackAnimator { get; private set; }

    public ISwordDamage SwordDamage { get; private set; }

    // 초기화 메서드
    public void Initialize(IMoveInput moveInput, ICameraDirection cameraDirection, PlayerMotor playerMotor, MovementData movementData, 
        PlayerStateMachine playerStateMachine, PlayerLocomotionCalculator playerLocomotionCalculator, IStaminaConsumer staminaConsumer,
        ISprintInput sprintInput, IRollRequest rollRequest, RollData rollData, IInvincibility invincibility, IDodgeAnimator dodgeAnimator,
        IAttackRequest attackRequest, AttackData attackData, IAttackAnimator attackAnimator, ISwordDamage swordDamage)
    {
        MoveInput = moveInput;
        CameraDirection = cameraDirection;
        PlayerMotor = playerMotor;
        MovementData = movementData;
        PlayerStateMachine = playerStateMachine;
        PlayerLocomotionCalculator = playerLocomotionCalculator;
        StaminaConsumer = staminaConsumer;
        SprintInput = sprintInput;
        RollRequest = rollRequest;
        RollData = rollData;
        Invincibility = invincibility;
        DodgeAnimator = dodgeAnimator;
        AttackRequest = attackRequest;
        AttackData = attackData;
        AttackAnimator = attackAnimator;
        SwordDamage = swordDamage;
    }

    // 초기화 메서드
    public void RegisterStates(IPlayerState playerIdleState, IPlayerState playerMoveState, 
        IPlayerState playerSprintState, IPlayerState playerRollState, IPlayerState playerAttackState)
    {
        PlayerIdleState = playerIdleState;
        PlayerMoveState = playerMoveState;
        PlayerSprintState = playerSprintState;
        PlayerRollState = playerRollState;
        PlayerAttackState = playerAttackState;
    }
}
