using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "UpgradeSO/AttackPower", order = 0)]
public class AttackPowerSO : UpgradeAsset
{
    public override void Effect(PassiveUpgrade context)
    {
        context.m_Player.GainPower();
    }
}
