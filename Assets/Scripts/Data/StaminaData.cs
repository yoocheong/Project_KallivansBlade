using UnityEngine;

[CreateAssetMenu(fileName = "StaminaData", menuName = "ScriptableObject/Data/Stamina")]
public class StaminaData : ScriptableObject
{
    // === 필드 ===
    [SerializeField] private float _maxStamina;
    [SerializeField] private float _recoveryPerSecondStamina;
    [SerializeField] private float _recoveryDelay;

    // === 프로퍼티 ===
    public float MaxStamina => _maxStamina;
    public float RecoveryPerSecondStamina => _recoveryPerSecondStamina;
    public float RecoveryDelay => _recoveryDelay;
}
