using UnityEngine;

public class SwordDamage : MonoBehaviour, ISwordDamage
{
    [SerializeField] private SwordData _swordData;

    public float GetEquippedSwordDamage()
    {
        return _swordData.SwordDamage;
    }
}
