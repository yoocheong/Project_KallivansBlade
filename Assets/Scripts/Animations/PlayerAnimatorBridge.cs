using UnityEngine;

// 이동 상태를 애니메이터 파라미터로 전달하는 클래스
public class PlayerAnimatorBridge : MonoBehaviour, IDodgeAnimator, IAttackAnimator
{
    // === 필드 ===
    // 파라미터 해시 (매번 문자열 변환하지 않도록 캐싱)
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int RollHash = Animator.StringToHash("Roll");
    private static readonly int BackstepHash = Animator.StringToHash("Backstep");
    private static readonly int ComboIndexHash = Animator.StringToHash("ComboIndex");
    private static readonly int LightAttackHash = Animator.StringToHash("LightAttack");
    private static readonly int HeavyAttackHash = Animator.StringToHash("HeavyAttack");

    [SerializeField] private float _dampTime = 0.1f;

    private Animator _animator;
    private PlayerMotor _playerMotor;

    // 초기화 메서드 (Player에서 Animator, PlayerMotor 참조 설정)
    public void Initialize(Animator animator, PlayerMotor playerMotor)
    {
        _animator = animator;
        _playerMotor = playerMotor;
    }

    private void Update()
    {
        // Speed 파라미터 반영
        UpdateMoveAnimation();
    }

    // 수평 이동 속력을 계산해 애니메이터의 Speed 파라미터에 반영하는 메서드
    private void UpdateMoveAnimation()
    {
        Vector3 horizontalVelocity = _playerMotor.HorizontalVelocity;
        // 낙하 속도 제외
        horizontalVelocity.y = 0;

        // 수평 이동 속력 계산
        float horizontalSpeed = horizontalVelocity.magnitude;

        // 애니메이터의 Speed 파라미터에 반영
        _animator.SetFloat(SpeedHash, horizontalSpeed, _dampTime, Time.deltaTime);
    }

    public void PlayBackstep()
    {
        _animator.SetTrigger(BackstepHash);
    }

    public void PlayRoll()
    {
        _animator.SetTrigger(RollHash);
    }

    public void PlayLightAttack(int comboIndex)
    {
        _animator.SetInteger(ComboIndexHash, comboIndex);
        _animator.SetTrigger(LightAttackHash);
    }

    public void PlayHeavyAttack()
    {
        _animator.SetTrigger(HeavyAttackHash);
    }
}
