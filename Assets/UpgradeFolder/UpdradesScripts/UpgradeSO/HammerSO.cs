using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "UpgradeSO/Hammer", order = 0)]
public class HammerSO : UpgradeAsset
{
    public override void Effect(PassiveUpgrade context)
    {
        context.m_UpgradeManager.UnlockOrbital();
    }
}
