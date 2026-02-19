using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField]private bool m_IsFireBallUnlock = false;
    [SerializeField] private GameObject m_FireBallScript;

    private UI_Manager m_UiManager;

    private PlayerBehavior m_Player;
    private void Awake()
    {
        m_UiManager = FindFirstObjectByType<UI_Manager>();
        m_Player = FindFirstObjectByType<PlayerBehavior>();
    }
    private void Update()
    {
        if (m_IsFireBallUnlock)
        {
            Instantiate(m_FireBallScript);
            m_IsFireBallUnlock = false;
        }
    }
    public void UnlockFireBall()
    {
        m_IsFireBallUnlock = true;
        m_Player.m_GainLevelWasCalled = false;
    } 
}
