using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AttackData", menuName = "ScriptableObject/Data/Attack")]
public class AttackData : ScriptableObject
{
    [SerializeField] private float _baseDamage;
    [SerializeField] private List<AttackStepData> _lightAttackSteps;
    [SerializeField] private AttackStepData _heavyAttackStep;

    public float BaseDamage => _baseDamage;
    public List<AttackStepData> LightAttackSteps => _lightAttackSteps;
    public AttackStepData HeavyAttackStep => _heavyAttackStep;
}
