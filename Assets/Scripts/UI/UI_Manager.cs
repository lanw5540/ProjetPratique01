using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class UI_Manager : MonoBehaviour
{
    private PlayerBehavior m_Player;
    private GameManager m_Game;
    [Header("UI Component")]
    [SerializeField]private Slider m_XpBar;
    [SerializeField]private Slider m_HealthBar;

    [SerializeField] private TextMeshProUGUI m_LevelText; 
    [SerializeField] private TextMeshProUGUI m_GameTimerMinute; 
    [SerializeField] private TextMeshProUGUI m_GameTimerSecond; 
    

    private void Awake()
    {
        m_Player = FindFirstObjectByType<PlayerBehavior>();
        m_Game = FindFirstObjectByType<GameManager>();

        m_XpBar.maxValue = m_Player.m_XpForNextLevel;
        m_XpBar.value = m_Player.m_PlayerXP;

        m_HealthBar.maxValue = m_Player.m_Health;
        m_HealthBar.value = m_Player.m_CurrentHealth;

        m_LevelText.SetText(m_Player.m_PlayerLevel.ToString());

        m_GameTimerMinute.SetText(m_Game.m_Minute.ToString());
        m_GameTimerSecond.SetText(m_Game.m_Second.ToString());

    }
    private void Update()
    {
        m_XpBar.maxValue = m_Player.m_XpForNextLevel;
        m_XpBar.value = m_Player.m_PlayerXP;

        m_HealthBar.maxValue = m_Player.m_Health;
        m_HealthBar.value = m_Player.m_CurrentHealth;

        m_LevelText.SetText(m_Player.m_PlayerLevel.ToString());

        m_GameTimerMinute.SetText(m_Game.m_Minute.ToString());
        m_GameTimerSecond.SetText(m_Game.m_Second.ToString());
    }
}
