using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] private bool m_IsFireBallUnlock = false;
    [SerializeField] private GameObject m_FireBallScript;

    private UI_Manager m_UiManager;

    //test
    private GameObject m_fireball;

    private PlayerBehavior m_Player;
    private void Awake()
    {
        m_UiManager = FindFirstObjectByType<UI_Manager>();
        m_Player = FindFirstObjectByType<PlayerBehavior>();
    }

    public void UnlockFireBall()
    {
        m_IsFireBallUnlock = true;

        if (m_fireball == null)
        {
            m_fireball = Instantiate(m_FireBallScript);
            m_Player.m_GainLevelWasCalled = false;
        }
        
    }
}
