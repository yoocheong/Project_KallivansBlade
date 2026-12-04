using UnityEngine;

public class PlayerAnimatorBridge : MonoBehaviour
{
    private static readonly int Speed = Animator.StringToHash("Speed");

    [SerializeField] private float _dampTime = 0.1f;

    private Animator _animator;
    private PlayerMotor _playerMotor;

    public void Initialize(Animator animator, PlayerMotor playerMotor)
    {
        _animator = animator;
        _playerMotor = playerMotor;
    }

    private void Update()
    {
        Vector3 horizontalVelocity = _playerMotor.HorizontalVelocity;
        horizontalVelocity.y = 0;

        float horizontalSpeed = horizontalVelocity.magnitude;

        _animator.SetFloat(Speed, horizontalSpeed, _dampTime, Time.deltaTime);
    }
}
