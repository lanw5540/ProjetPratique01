using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "UpgradeSO/MaxHealth", order = 0)]
public class MaxHealthSO : UpgradeAsset
{
    public override void Effect(PassiveUpgrade context)
    {
        context.m_Player.GainHealth();
    }
}
