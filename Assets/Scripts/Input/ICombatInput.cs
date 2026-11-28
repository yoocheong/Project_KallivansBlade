using System;

public interface ICombatInput
{
    public event Action LightAttackPressed;
    public event Action HeavyAttackPressed;

    public event Action GuardStarted;
    public event Action GuardEnded;

    public event Action ParryPressed;

    public event Action DodgeStarted;
    public event Action DodgeEnded;

    public event Action LockOnPressed;
}
