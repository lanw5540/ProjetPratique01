using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "UpgradeSO/LightRange", order = 0)]
public class LightRangeSO : UpgradeAsset
{
    public override void Effect(PassiveUpgrade context)
    {
        context.m_Game.m_Torch.IncrementLightRadius();
    }
}
