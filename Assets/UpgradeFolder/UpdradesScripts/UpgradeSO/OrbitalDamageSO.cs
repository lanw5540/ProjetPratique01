using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "UpgradeSO/OrbitalDamage", order = 0)]
public class OrbitalDamageSO : UpgradeAsset
{
    public override void Effect(PassiveUpgrade context)
    {
        if (context.m_Orbitale != null)
        {
            context.m_Orbitale.IncrementOrbitalDamage();
        }
    }
}
