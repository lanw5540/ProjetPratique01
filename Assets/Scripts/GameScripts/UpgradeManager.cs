using UnityEngine;

public class UpgradeManager : MonoBehaviour
{

    [SerializeField] private GameObject m_FireBallScript;
    [SerializeField] private OrbitaleSphere m_OrbitalScript;
    private PassiveUpgrade m_PassiveUpgrade;

    private GameManager m_Game;

    //test
    private GameObject m_fireball;
    private GameObject m_Orbital;
    private PlayerBehavior m_Player;
    private void Awake()
    {
        m_Game = GetComponentInParent<GameManager>();
        m_Player = m_Game.m_Player;
        m_PassiveUpgrade = GetComponentInChildren<PassiveUpgrade>();
    }

    public void UnlockFireBall()
    {
  

        if (m_fireball == null)
        {
            m_fireball = Instantiate(m_FireBallScript);
            m_PassiveUpgrade.SetFireballUnlock(true);
            m_PassiveUpgrade.AddUpgradeNameToList("++Projectil");
            m_PassiveUpgrade.AddUpgradeNameToList("FireDamage++");
            m_PassiveUpgrade.m_ListNameUpgrade.Remove("FireBall");
        }
        
    }
    public void UnlockOrbital()
    {
        if(m_Orbital == null)
        {
            m_Orbital = Instantiate(new GameObject());
            m_Orbital.AddComponent<OrbitaleSphere>();
            m_Orbital.GetComponent<OrbitaleSphere>().SetToOneOrbitalBeginGame();
            m_PassiveUpgrade.SetOrbitalUnlock(true);
            m_PassiveUpgrade.AddUpgradeNameToList("++Orbital");
            m_PassiveUpgrade.AddUpgradeNameToList("OrbitalDamage++");
            m_PassiveUpgrade.m_ListNameUpgrade.Remove("OrbitalSphere");

        }
    }
    public void UnlockHolyLight()
    {
        m_PassiveUpgrade.SetHolyLightUnlock(true);
        m_Game.m_Torch.UnlockHolyLight();
        m_PassiveUpgrade.m_ListNameUpgrade.Remove("HolyLight");
        m_PassiveUpgrade.m_ListNameUpgrade.Add("++LightDamage");
    }
}
