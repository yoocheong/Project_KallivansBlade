using UnityEngine;

public class Player : MonoBehaviour
{
    private IMoveInput _moveInput;
    private PlayerMotor _playerMotor;
    private PlayerLocomotion _playerLocomotion;
    private ICameraDirection _cameraDirection;
    [SerializeField] private MovementData _movementData;

    private PlayerAnimatorBridge _playerAnimatorBridge;

    private void Awake()
    {
        //
        _moveInput = GetComponent<IMoveInput>();
        _playerMotor = GetComponent<PlayerMotor>();
        _playerLocomotion = GetComponent<PlayerLocomotion>();

        _playerAnimatorBridge = GetComponent<PlayerAnimatorBridge>();

        Camera camera = Camera.main;
        if (camera != null)
        {
            _cameraDirection = camera.GetComponent<ICameraDirection>();
        }
        else
        {
            Debug.LogError("Main Camera not found. Check the MainCamera Tag.");
        }

        if (_playerLocomotion == null)
        {
            Debug.LogError("PlayerLocomotion is missing.");
            return;
        }

        if (_moveInput == null)
        {
            Debug.LogError("IMoveInput is missing.");
            _playerLocomotion.enabled = false;
            return;
        }

        if (_cameraDirection == null)
        {
            Debug.LogError("ICameraDirection is missing.");
            _playerLocomotion.enabled = false;
            return;
        }

        if (_playerMotor == null)
        {
            Debug.LogError("PlayerMotor is missing.");
            _playerLocomotion.enabled = false;
            return;
        }

        if (_movementData == null)
        {
            Debug.LogError("MovementData is not assigned.");
            _playerLocomotion.enabled = false;
            return;
        }

        _playerLocomotion.Initialize(_moveInput, _cameraDirection, _playerMotor, _movementData);

        //
        if (_playerAnimatorBridge == null)
        {
            Debug.LogError("PlayerAnimatorBridge is missing.");
            return;
        }

        Animator animator = _playerAnimatorBridge.GetComponentInChildren<Animator>();

        if (animator == null)
        {
            Debug.LogError("Animator is missing.");
            _playerAnimatorBridge.enabled = false;
            return;
        }

        _playerAnimatorBridge.Initialize(animator, _playerMotor);

    }

}
