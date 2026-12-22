using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInvincibility : MonoBehaviour, IInvincibility
{
    private readonly HashSet<InvincibleReason> _reasons = new HashSet<InvincibleReason>();

    public bool IsInvincible => _reasons.Count > 0;

    public event Action<bool> InvincibilityChanged;

    public void AddReason(InvincibleReason reason)
    {
        bool wasInvincible = IsInvincible;
        _reasons.Add(reason);

        if (wasInvincible != IsInvincible)
        {
            InvincibilityChanged?.Invoke(true);
        }
    }

    public void RemoveReason(InvincibleReason reason)
    {
        bool wasInvincible = IsInvincible;
        _reasons.Remove(reason);

        if (wasInvincible != IsInvincible)
        {
            InvincibilityChanged?.Invoke(false);
        }
    }

    private void OnDisable()
    {
        bool wasInvincible = IsInvincible;
        _reasons.Clear();

        if (wasInvincible != IsInvincible)
        {
            InvincibilityChanged?.Invoke(false);
        }
    }
}
