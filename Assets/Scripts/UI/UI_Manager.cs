using NUnit.Framework;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;


public class UI_Manager : MonoBehaviour
{
    [SerializeField] private PlayerBehavior m_Player;
    private GameManager m_Game;
    private PassiveUpgrade m_PassiveUpgrade;
    private bool m_IsActive = false;
    [Header("UI Component")]
    [SerializeField] private Slider m_XpBar;
    [SerializeField] private Slider m_HealthBar;

    [SerializeField] private TextMeshProUGUI m_LevelText;
    [SerializeField] private TextMeshProUGUI m_GameTimerMinute;
    [SerializeField] private TextMeshProUGUI m_GameTimerSecond;

    [SerializeField] private Button m_UpgradeButton;

    [Header("Upgrade")]
    private Button m_PrefabButton;
   // private List<Button> m_ButtonList;
    public bool m_UpgradeChoiceIsVisible = false;

    
    private void Awake()
    {
        m_PassiveUpgrade = FindFirstObjectByType<PassiveUpgrade>();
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
        m_UpgradeButton.GetComponentInChildren<TextMeshProUGUI>().enabled = false;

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

        if (m_Player.GainLevel())
        {
            m_UpgradeChoiceIsVisible = true;
            
        }
        else { m_UpgradeChoiceIsVisible = false; }

        MakeUpgradeVisible(m_UpgradeChoiceIsVisible);
        
    }

    private void MakeUpgradeVisible(bool isVisible)
    {
        if (isVisible)
        {
            m_UpgradeButton.enabled = isVisible;
            m_UpgradeButton.GetComponent<Image>().enabled = isVisible;
            m_UpgradeButton.GetComponentInChildren<TextMeshProUGUI>().enabled = isVisible;
            GenerateButtonChoice();


        }
        
    }

    public void ButtonUpgradeClose()
    {
        m_UpgradeChoiceIsVisible = false;
        m_UpgradeButton.enabled = false;
        m_UpgradeButton.GetComponent<Image>().enabled = false;
        m_UpgradeButton.GetComponentInChildren<TextMeshProUGUI>().enabled = false;
        Time.timeScale = 1;
    }
    
    private void GenerateButtonChoice()
    {
        m_UpgradeButton.GetComponentInChildren<TextMeshProUGUI>().SetText(m_PassiveUpgrade.m_UpgradeName);
        m_UpgradeButton.onClick.AddListener(m_PassiveUpgrade.IncrementProjectile);
    }
   
}
