using UnityEngine;

public class DodgeSprintInterpreter : MonoBehaviour, ISprintInput, IRollRequest
{
    // === 필드 ===
    [SerializeField] private DodgeSprintData _dodgeSprintData;
    private ICombatInput _combatInput;
    private float _pressStartTime;
    private float _rollRequestTime = float.NegativeInfinity;
    private bool _isPressing;
    private bool _isSprintLocked;

    // === 프로퍼티 ===
    // 누르고 있는 중이고 현재시간에서 누른 시간을 뺀 값이 기준 시간 이상이고 달리기가 잠겨있지 않다면 참
    public bool IsSprinting => _isPressing && Time.time - _pressStartTime >= _dodgeSprintData.HoldThreshold && !_isSprintLocked;

    private void Awake()
    {
        _combatInput = GetComponent<ICombatInput>();

        if (_dodgeSprintData == null)
        {
            Debug.LogError("DodgeSprintData is not assigned.", this);
            enabled = false;
        }

        if (_combatInput == null)
        {
            Debug.LogError("ICombatInput is missing.", this);
            enabled = false;
        }
    }

    // 컴포넌트가 켜질 때 이벤트 구독
    private void OnEnable()
    {
        _combatInput.DodgePressed += OnDodgePressed;
        _combatInput.DodgeReleased += OnDodgeReleased;
    }

    // 컴포넌트가 꺼질 때 이벤트 해제
    private void OnDisable()
    {
        _isPressing = false;
        _isSprintLocked = false;
        _rollRequestTime = float.NegativeInfinity;

        if (_combatInput != null)
        {
            _combatInput.DodgePressed -= OnDodgePressed;
            _combatInput.DodgeReleased -= OnDodgeReleased;
        }
    }

    // 달리기 잠그는 메서드
    public void LockSprint()
    {
        _isSprintLocked = true;
    }

    public bool TryConsumeRollRequest()
    {
        // 현재 시간에서 구르기 요청 시간을 뺀 값이 구르기 버퍼타임보다 작으면 실행
        if (Time.time - _rollRequestTime < _dodgeSprintData.RollBufferTime)
        {
            _rollRequestTime = float.NegativeInfinity;
            return true;
        }

        return false;
    }

    // 눌렀을때 호출되는 메서드
    private void OnDodgePressed()
    {
        _isPressing = true;
        _pressStartTime = Time.time;
        _isSprintLocked = false;
    }

    // 땠을때 호출되는 메서드
    private void OnDodgeReleased()
    {
        if (_isPressing == false)
        {
            return;
        }

        // 누른 시간이 기준 시간보다 짧다면 구르기 요청 시간을 현재 시간으로
        if (Time.time - _pressStartTime < _dodgeSprintData.HoldThreshold)
        {
            _rollRequestTime = Time.time;
        }
        _isPressing = false;
    }
}
