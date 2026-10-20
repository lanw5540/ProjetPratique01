using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "UpgradeSO/OrbitalCount", order = 0)]
public class OrbitalCountSO : UpgradeAsset
{
    public override void Effect(PassiveUpgrade context)
    {
        if (context.m_Orbitale != null)
        {
            context.m_Orbitale.IncrementOrbitalNumbers();
        }
    }
}
