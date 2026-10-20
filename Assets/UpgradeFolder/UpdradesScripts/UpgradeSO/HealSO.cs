using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "UpgradeSO/Heal", order = 0)]
public class HealSO : UpgradeAsset
{
    [SerializeField] private float m_HealAmount = 10;

    public override void Effect(PassiveUpgrade context)
    {
        context.m_Player.m_CurrentHealth += m_HealAmount;
    }
}
