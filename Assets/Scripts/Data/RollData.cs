using UnityEngine;

[CreateAssetMenu(fileName = "RollData", menuName = "ScriptableObject/Data/Roll")]
public class RollData : ScriptableObject
{
    [SerializeField] private float _rollDuration;
    [SerializeField] private float _rollSpeed;
    [SerializeField] private AnimationCurve _rollSpeedCurve;

    [SerializeField] private float _backstepDuration;
    [SerializeField] private float _backstepSpeed;
    [SerializeField] private AnimationCurve _backstepSpeedCurve;

    [SerializeField] private float _staminaCost;

    [SerializeField] private float _invincibleStartRatio;
    [SerializeField] private float _invincibleEndRatio;
    [SerializeField] private float _cancelStartRatio;


    public float RollDuration => _rollDuration;
    public float RollSpeed => _rollSpeed;
    public AnimationCurve RollSpeedCurve => _rollSpeedCurve;

    public float BackstepDuration => _backstepDuration;
    public float BackstepSpeed => _backstepSpeed;
    public AnimationCurve BackstepSpeedCurve => _backstepSpeedCurve;

    public float StaminaCost => _staminaCost;

    public float InvincibleStartRatio => _invincibleStartRatio;
    public float InvincibleEndRatio => _invincibleEndRatio;
    public float CancelStartRatio => _cancelStartRatio;
}
