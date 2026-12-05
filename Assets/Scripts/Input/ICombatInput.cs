using System;

public interface ICombatInput
{
    public event Action LightAttackPressed;
    public event Action HeavyAttackPressed;

    public event Action GuardPressed;
    public event Action GuardReleased;

    public event Action ParryPressed;

    public event Action DodgePressed;
    public event Action DodgeReleased;

    public event Action LockOnPressed;
}
