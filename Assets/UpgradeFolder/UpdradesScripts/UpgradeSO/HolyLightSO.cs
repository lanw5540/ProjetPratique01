using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "UpgradeSO/HolyLight", order = 0)]
public class HolyLightSO : UpgradeAsset
{
    [SerializeField] private float m_LightRadius = 1;
    [SerializeField] private GameObject m_DammageEffect;
    [SerializeField] private Color m_HolyLightColor = new Color(1f, 0.78f, 0.25f);
    [SerializeField] private float m_ColorTransitionDuration = 1f;
    public override void Effect(PassiveUpgrade context)
    {
        context.m_UpgradeManager.UnlockHolyLight();
        context.m_Game.m_Torch.SetLightColor(m_HolyLightColor, m_ColorTransitionDuration);
    }
}
