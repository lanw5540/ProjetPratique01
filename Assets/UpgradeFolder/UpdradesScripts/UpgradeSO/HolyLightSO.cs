using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "UpgradeSO/HolyLight", order = 0)]
public class HolyLightSO : UpgradeAsset
{
    [SerializeField] private float m_LightRadius = 1;
    [SerializeField] private GameObject m_DammageEffect;
    public override void Effect(PassiveUpgrade context)
    {
        context.m_UpgradeManager.UnlockHolyLight();
    }
}
