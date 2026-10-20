using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "UpgradeSO/LightDamage", order = 0)]
public class LightDamageSO : UpgradeAsset
{
    public override void Effect(PassiveUpgrade context)
    {
        context.m_Game.m_Torch.IncrementLightDamage();
    }
}
