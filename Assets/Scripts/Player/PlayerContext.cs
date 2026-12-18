public class PlayerContext
{
    // === 프로퍼티 ===
    public IMoveInput MoveInput { get; private set; }
    public ICameraDirection CameraDirection { get; private set; }
    public PlayerMotor PlayerMotor { get; private set; }
    public MovementData MovementData { get; private set; }
    public PlayerStateMachine PlayerStateMachine { get; private set; }
    public PlayerLocomotionCalculator PlayerLocomotionCalculator { get; private set; }

    public IPlayerState PlayerIdleState { get; private set; }
    public IPlayerState PlayerMoveState { get; private set; }

    public IStaminaConsumer StaminaConsumer { get; private set; }

    public ISprintInput SprintInput { get; private set; }
    public IRollRequest RollRequest { get; private set; }

    public IPlayerState PlayerSprintState { get; private set; }

    public void Initialize(IMoveInput moveInput, ICameraDirection cameraDirection, PlayerMotor playerMotor, MovementData movementData, 
        PlayerStateMachine playerStateMachine, PlayerLocomotionCalculator playerLocomotionCalculator, IStaminaConsumer staminaConsumer,
        ISprintInput sprintInput, IRollRequest rollRequest)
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
    }

    public void RegisterStates(IPlayerState playerIdleState, IPlayerState playerMoveState, IPlayerState playerSprintState)
    {
        PlayerIdleState = playerIdleState;
        PlayerMoveState = playerMoveState;
        PlayerSprintState = playerSprintState;
    }
}
