using UnityEngine;

public interface IAttackRequest
{
    public bool HasRequest { get; }
    public bool TryConsumeAttackRequest(out AttackType attackType);
}
