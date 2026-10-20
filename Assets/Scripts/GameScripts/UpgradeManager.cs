using UnityEngine;

public class UpgradeManager : MonoBehaviour
{

    [SerializeField] private GameObject m_FireBallScript;
    [SerializeField] private OrbitaleSphere m_OrbitalScript;

    private GameManager m_Game;

    //test
    private GameObject m_fireball;
    private GameObject m_Orbital;
    private PlayerBehavior m_Player;
    private void Awake()
    {
        m_Game = GetComponentInParent<GameManager>();
        m_Player = m_Game.m_Player;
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
        if(m_Orbital == null)
        {
            m_Orbital = Instantiate(new GameObject());
            m_Orbital.AddComponent<OrbitaleSphere>();
            m_Orbital.GetComponent<OrbitaleSphere>().SetToOneOrbitalBeginGame();
        }
    }
    public void UnlockHolyLight()
    {
        m_Game.m_Torch.UnlockHolyLight();
    }
}
