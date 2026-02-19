using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class UI_Manager : MonoBehaviour
{
    private PlayerBehavior m_Player;
    private GameManager m_Game;

    private bool m_IsActive = false;
    [Header("UI Component")]
    [SerializeField] private Slider m_XpBar;
    [SerializeField] private Slider m_HealthBar;

    [SerializeField] private TextMeshProUGUI m_LevelText;
    [SerializeField] private TextMeshProUGUI m_GameTimerMinute;
    [SerializeField] private TextMeshProUGUI m_GameTimerSecond;

    [SerializeField] private Button m_UpgradeButton;

    [Header("Upgrade")]
    public bool m_UpgradeChoiceIsVisible;
    private void Awake()
    {
        m_Player = FindFirstObjectByType<PlayerBehavior>();
        m_Game = FindFirstObjectByType<GameManager>();
        //xp bar
        m_XpBar.maxValue = m_Player.m_XpForNextLevel;
        m_XpBar.value = m_Player.m_PlayerXP;
        //player health
        m_HealthBar.maxValue = m_Player.m_Health;
        m_HealthBar.value = m_Player.m_CurrentHealth;
        //level
        m_LevelText.SetText(m_Player.m_PlayerLevel.ToString());
        //Timer
        m_GameTimerMinute.SetText(m_Game.m_Minute.ToString());
        m_GameTimerSecond.SetText(m_Game.m_Second.ToString());
        //Upgrade
        m_UpgradeButton.enabled = false;
        m_UpgradeButton.GetComponent<Image>().enabled = false;

    }
    private void Update()
    {
        //xp bar
        m_XpBar.maxValue = m_Player.m_XpForNextLevel;
        m_XpBar.value = m_Player.m_PlayerXP;
        //player health
        m_HealthBar.maxValue = m_Player.m_Health;
        m_HealthBar.value = m_Player.m_CurrentHealth;
        //level
        m_LevelText.SetText(m_Player.m_PlayerLevel.ToString());
        //Timer
        m_GameTimerMinute.SetText(m_Game.m_Minute.ToString());
        m_GameTimerSecond.SetText(m_Game.m_Second.ToString());
        //Upgrade
        if (m_Player.m_GainLevelWasCalled)
        {
            MakeUpgradeVisible(m_IsActive);
        }
    }

    private void MakeUpgradeVisible(bool isVisible)
    {
        m_UpgradeButton.enabled = isVisible;
        m_UpgradeButton.GetComponent<Image>().enabled = isVisible;
       
    }
}
