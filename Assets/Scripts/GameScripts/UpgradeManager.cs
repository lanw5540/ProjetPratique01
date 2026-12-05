using UnityEngine;

public class UpgradeManager : MonoBehaviour
{

    [SerializeField] private GameObject m_FireBallScript;
    [SerializeField] private OrbitaleSphere m_OrbitalScript;

    private GameManager m_Game;
    private PassiveUpgrade m_PassiveUpgrade;
    private UI_Manager m_UI;

    private GameObject m_fireball;
    private GameObject m_Orbital;
    private PlayerBehavior m_Player;
    private void Awake()
    {
        m_Game = GetComponentInParent<GameManager>();
        m_Player = m_Game.m_Player;
        m_PassiveUpgrade = GetComponentInChildren<PassiveUpgrade>();
        m_UI = m_Game.GetComponentInChildren<UI_Manager>();
    }

    public void UnlockFireBall()
    {
        if (m_fireball == null)
        {
            m_fireball = Instantiate(m_FireBallScript);
        }
    }
    public void UnlockOrbital()
    {
        if (m_Orbital == null)
        {
            m_Orbital = new GameObject("OrbitaleSphere");
            OrbitaleSphere orbital = m_Orbital.AddComponent<OrbitaleSphere>();
            orbital.Initialize(m_Player, m_PassiveUpgrade, m_UI);
            orbital.SetToOneOrbitalBeginGame();
        }
    }
    public void UnlockHolyLight()
    {
        m_Game.m_Torch.UnlockHolyLight();
    }
}
