using UnityEngine;

[CreateAssetMenu(fileName = "DodgeSprintData", menuName = "ScriptableObject/Data/DodgeSprint")]
public class DodgeSprintData : ScriptableObject
{
    [SerializeField] private float _holdThreshold = 0.25f;
    [SerializeField] private float _rollBufferTime = 0.2f;

    public float HoldThreshold => _holdThreshold;
    public float RollBufferTime => _rollBufferTime;
}
