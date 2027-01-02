using UnityEngine;

public class AttackInputBuffer : MonoBehaviour, IAttackRequest
{
    // === 필드 ===
    [SerializeField] private float _bufferTime = 0.6f;
    private float _requestTime = float.NegativeInfinity;
    private ICombatInput _combatInput;
    private AttackType _requestType;

    // === 프로퍼티 ===
    // 누른 시간이 버퍼타임 지났나 안지났나 알려주는 프로퍼티
    public bool HasRequest => Time.time - _requestTime < _bufferTime;

    private void Awake()
    {
        _combatInput = GetComponent<ICombatInput>();

        if ( _combatInput == null )
        {
            Debug.LogError("ICombatInput is missing.", this);
            enabled = false;
            return;
        }
    }

    // 컴포넌트가 켜질 때 이벤트 구독
    private void OnEnable()
    {
        _combatInput.LightAttackPressed += OnLightAttackPressed;
        _combatInput.HeavyAttackPressed += OnHeavyAttackPressed;
    }

    // 컴포넌트가 꺼질 때 이벤트 해제 
    private void OnDisable()
    {
        _combatInput.LightAttackPressed -= OnLightAttackPressed;
        _combatInput.HeavyAttackPressed -= OnHeavyAttackPressed;
    }

    // 약공격 눌렀을때 호출되는 메서드
    private void OnLightAttackPressed()
    {
        _requestType = AttackType.lightAttack;
        _requestTime = Time.time;
    }

    // 강공격 눌렀을때 호출되는 메서드
    private void OnHeavyAttackPressed()
    {
        _requestType = AttackType.heavyAttack;
        _requestTime = Time.time;
    }

    // 공격 종류 꺼내주고 지우는 메서드
    public bool TryConsumeAttackRequest(out AttackType attackType)
    {
        attackType = _requestType;

        if (!HasRequest)
        {
            return false;
        }

        _requestTime = float.NegativeInfinity;
        return true;
    }
}