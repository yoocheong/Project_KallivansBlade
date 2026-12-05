using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour, PlayerControls.IPlayerActions, IMoveInput, ILookInput, ICombatInput, IInteractInput
{
    // === PlayerControls 필드 ===
    private PlayerControls _playerControls;

    // === IMoveInput 누르고 있는 동안 유지되는 값 ===
    public Vector2 Move { get; private set; }

    // === ILookInput 누르고 있는 동안 유지되는 값 ===
    public Vector2 Look { get; private set; }

    // === ICombatInput 버튼을 누른 순간 알림 보냄 ===
    public event Action LightAttackPressed;
    public event Action HeavyAttackPressed;

    public event Action GuardPressed;
    public event Action GuardReleased;

    public event Action ParryPressed;

    public event Action DodgePressed;
    public event Action DodgeReleased;

    public event Action LockOnPressed;

    // === IInteractInput ===
    public event Action InteractPressed;

    private void Awake()
    {
        _playerControls = new PlayerControls();
    }

    // 콜백 등록후 액션 맵 입력 켬
    private void OnEnable()
    {
        _playerControls.Player.SetCallbacks(this);
        _playerControls.Player.Enable();
    }

    // 액션 맵 입력 끄고 콜백 해제
    // 끄기를 먼저 한 이유는 콜백이 연결돼 있어야 이동값 초기화와 종료 알림이 정상적으로 전달되서이다.
    private void OnDisable()
    {
        _playerControls.Player.Disable();
        _playerControls.Player.RemoveCallbacks(this);
    }

    // 직접 해제
    private void OnDestroy()
    {
        _playerControls.Dispose();
    }
    
    // === 이동 입력 ===

    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Move = context.ReadValue<Vector2>();
        }
        else if (context.canceled)
        {
            Move = Vector2.zero;
        }
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Look = context.ReadValue<Vector2>();
        }
        else if (context.canceled)
        {
            Look = Vector2.zero;
        }
    }

    // === 전투 입력 ===

    public void OnLightAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            LightAttackPressed?.Invoke();
        }
    }

    public void OnHeavyAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            HeavyAttackPressed?.Invoke();
        }
    }

    public void OnGuard(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            GuardPressed?.Invoke();
        }
        else if (context.canceled)
        {
            GuardReleased?.Invoke();
        }
    }

    public void OnParry(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            ParryPressed?.Invoke();
        }
    }

    public void OnDodge(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            DodgePressed?.Invoke();
        }
        else if (context.canceled)
        {
            DodgeReleased?.Invoke();
        }
    }

    public void OnLockOn(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            LockOnPressed?.Invoke();
        }
    }

    // === 상호작용 입력 ===

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            InteractPressed?.Invoke();
        }
    }

    // === 미구현 ===

    public void OnInventory(InputAction.CallbackContext context)
    {

    }

    public void OnUseItem(InputAction.CallbackContext context)
    {

    }

    public void OnPause(InputAction.CallbackContext context)
    { 

    }

}
