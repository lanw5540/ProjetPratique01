using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "UpgradeSO/FireBall", order = 0)]
public class FireBallSO : UpgradeAsset
{
    public override void Effect(PassiveUpgrade context)
    {
        context.m_UpgradeManager.UnlockFireBall();
    }
}
