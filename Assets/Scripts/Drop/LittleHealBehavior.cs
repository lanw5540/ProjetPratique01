using UnityEngine;

public class LittleHealBehavior : GatherableBehavior
{
    [SerializeField] private float m_HealAmount = 1f;
    public override void GatherEffect()
    {
        PlayerBehavior.Instance.m_CurrentHealth += m_HealAmount;
    }
}
