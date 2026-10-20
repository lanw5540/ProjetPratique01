using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "UpgradeSO/FireDamage", order = 0)]
public class FireDamageSO : UpgradeAsset
{
    public override void Effect(PassiveUpgrade context)
    {
        context.m_Player.IncrementFireDamage();
    }
}
