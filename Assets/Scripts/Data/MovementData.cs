using UnityEngine;

[CreateAssetMenu(fileName = "MovementData", menuName = "ScriptableObject/Data/Movement")]
public class MovementData : ScriptableObject
{
    // === 필드 ===
    [SerializeField] private float _walkSpeed;
    [SerializeField] private float _sprintSpeed;

    [SerializeField] private float _rotationSpeed;

    [SerializeField] private float _acceleration;

    [SerializeField] private float _gravity;

    // === 프로퍼티 ===
    public float WalkSpeed => _walkSpeed;
    public float SprintSpeed => _sprintSpeed;

    public float RotationSpeed => _rotationSpeed;

    public float Acceleration => _acceleration;

    public float Gravity => _gravity;
}
