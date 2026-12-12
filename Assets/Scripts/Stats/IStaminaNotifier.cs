using System;

public interface IStaminaNotifier
{
    public event Action<float, float> StaminaChanged;

    public float CurrentStamina { get; }
    public float MaxStamina { get; }
}
