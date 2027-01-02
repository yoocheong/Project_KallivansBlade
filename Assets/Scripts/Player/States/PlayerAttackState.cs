using UnityEngine;

public class PlayerAttackState : IPlayerState
{
    // === 필드 ===
    private PlayerContext _playerContext;

    private AttackType _currentAttackType;

    private AttackStepData _currentStep;

    private float _elapsedTime;
    private int _currentComboIndex;

    // === 생성자 ===
    public PlayerAttackState(PlayerContext playerContext)
    {
        _playerContext = playerContext;
    }

    // 공격 상태 진입시 호출되는 메서드
    public void Enter()
    {
        _currentComboIndex = 0;
        BeginStep();
    }

    // 매 프레임 호출되는 메서드
    public void Tick()
    {
        _elapsedTime += Time.deltaTime;
        // 현재 공격 진행도
        float progress = Mathf.Clamp01(_elapsedTime / _currentStep._attackDuration);

        // 스태미나 쓸 수 있고, 공격 진행도가 콤보 시작 가능 단계 이상이고 공격 입력 있으면 콤보 메서드 호출
        if (_playerContext.StaminaConsumer.CanConsume() && progress >= _currentStep._comboStartRatio && _playerContext.AttackRequest.HasRequest)
        {
            ComboAttack();
        }

        // 모터 앞 방향과 현재 단계 속도 곱하기 만큼 이동
        _playerContext.PlayerMotor.SetHorizontalVelocity(_playerContext.PlayerMotor.Forward * _currentStep._stepSpeed);

        // 현재 공격 시간이 지났으면 실행
        if (_elapsedTime >= _currentStep._attackDuration)
        {
            // 움직임이 없으면 상태를 Idle로 전환
            if (_playerContext.MoveInput.Move == Vector2.zero)
            {
                _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerIdleState);
            }
            else   // 움직임이 있으면 상태를 Move로 전환
            {
                _playerContext.PlayerStateMachine.ChangeState(_playerContext.PlayerMoveState);
            }
        }
    }

    // 공격 상태 끝날시 호출되는 메서드
    public void Exit()
    {
        // 전진하던 속도가 다음 상태에 남지 않도록 0으로 지정
        _playerContext.PlayerLocomotionCalculator.SetCurrentSpeed(0f);
    }

    // 공격 메서드
    private void BeginStep()
    {
        _elapsedTime = 0f;

        // 현재 입력 들어온 공격 타입 저장 
        _playerContext.AttackRequest.TryConsumeAttackRequest(out _currentAttackType);

        // 강공격일시 실행
        if (_currentAttackType == AttackType.heavyAttack)
        {
            _currentComboIndex = -1;    // -1로 안하면 다음 일반공격할때 콤보로 나가서 이렇게 해둠
            _currentStep = _playerContext.AttackData.HeavyAttackStep;
            _playerContext.AttackAnimator.PlayHeavyAttack();
        }
        else   // 약공격일시 실행
        {
            _currentStep = _playerContext.AttackData.LightAttackSteps[_currentComboIndex];
            _playerContext.AttackAnimator.PlayLightAttack(_currentComboIndex);
        }

        // 현재 단계 스태미나 소모
        _playerContext.StaminaConsumer.Consume(_currentStep._staminaCost);

        // 이 밑은 테스트 코드
        float a = CalculateDamage();
        Debug.Log(a);
    }

    // 콤보 메서드
    private void ComboAttack()
    {
        // 맥스 콤보가 3연타니까 4연타 방지하기 위한 조건문
        if (_currentComboIndex == 2)
        {
            return;
        }

        _currentComboIndex++;
        BeginStep();
    }

    // 현재 데미지 반환 메서드
    public float CalculateDamage()
    {
        // 현재 장착중인 검 데미지를 갖고옴
        float swordDamage = _playerContext.SwordDamage.GetEquippedSwordDamage();

        // 현재 단계 데미지 배율과 검 데미지 곱한 후 totalDamage에 저장
        float totalDamage = _currentStep._damageMultiplier * swordDamage;

        return totalDamage;
    }
}
