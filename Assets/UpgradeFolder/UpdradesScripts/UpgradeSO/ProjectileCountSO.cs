using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "UpgradeSO/ProjectileCount", order = 0)]
public class ProjectileCountSO : UpgradeAsset
{
    public override void Effect(PassiveUpgrade context)
    {
        context.m_Player.SetNumberOfProjectile();
    }
}
