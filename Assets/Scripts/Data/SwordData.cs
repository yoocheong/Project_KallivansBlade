using UnityEngine;

[CreateAssetMenu(fileName = "SwordData", menuName = "ScriptableObject/Data/Sword")]
public class SwordData : ScriptableObject
{
    [SerializeField] private string _swordName;
    [SerializeField] private float _swordDamage;

    public string SwordName => _swordName;
    public float SwordDamage => _swordDamage;
}
