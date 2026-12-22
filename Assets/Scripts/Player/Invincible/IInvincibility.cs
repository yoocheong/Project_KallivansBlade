using UnityEngine;

public interface IInvincibility
{
    public bool IsInvincible { get; }
    public void AddReason(InvincibleReason reason);
    public void RemoveReason(InvincibleReason reason);
}
