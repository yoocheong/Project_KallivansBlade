using UnityEngine;

public class AttackInputBuffer : MonoBehaviour, IAttackRequest
{
    [SerializeField] private float _bufferTime = 0.6f;
    private ICombatInput _combatInput;
    private float _requestTime = float.NegativeInfinity;
    private AttackType _requestType;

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

    private void OnEnable()
    {
        _combatInput.LightAttackPressed += OnLightAttackPressed;
        _combatInput.HeavyAttackPressed += OnHeavyAttackPressed;
    }

    private void OnDisable()
    {
        _combatInput.LightAttackPressed -= OnLightAttackPressed;
        _combatInput.HeavyAttackPressed -= OnHeavyAttackPressed;
    }

    private void OnLightAttackPressed()
    {
        _requestType = AttackType.lightAttack;
        _requestTime = Time.time;
    }

    private void OnHeavyAttackPressed()
    {
        _requestType = AttackType.heavyAttack;
        _requestTime = Time.time;
    }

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