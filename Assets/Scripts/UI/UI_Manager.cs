using NUnit.Framework;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.VisualScripting;


public class UI_Manager : MonoBehaviour
{

    [SerializeField] private PlayerBehavior m_Player;
    private GameManager m_Game;
    private PassiveUpgrade m_PassiveUpgrade;
   // private bool m_IsActive = false;
    [Header("UI Component")]
    [SerializeField] private Slider m_XpBar;
    [SerializeField] private Slider m_HealthBar;

    [SerializeField] private TextMeshProUGUI m_LevelText;
    [SerializeField] private TextMeshProUGUI m_GameTimerMinute;
    [SerializeField] private TextMeshProUGUI m_GameTimerSecond;


    [Header("Stats Value")]
    [SerializeField] private Image m_StatsMenu;
    [SerializeField] private TextMeshProUGUI m_PowerValue;
    [SerializeField] private TextMeshProUGUI m_MaxHealthValue;
    [SerializeField] private TextMeshProUGUI m_ProjectileValue;
    [SerializeField] private TextMeshProUGUI m_OrbitalValue;

    [Header("Upgrade")]
    [SerializeField] private Button m_UpgradeButton;
    [SerializeField] private Image m_UpgradeBackground;
    [SerializeField] private List<Button> m_UpgradeButtonLists = new();
    [SerializeField] private List<Image> m_UpgradeDescriptionLists = new();
    private Button m_PrefabButton;
    // private List<Button> m_ButtonList;
    public bool m_UpgradeChoiceIsVisible = false;

    private OrbitaleSphere m_Orbital;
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
        ButtonUpgradeClose();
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


        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if(m_StatsMenu.enabled == false)
            {
                m_StatsMenu.enabled = true;
            }
            else if(m_StatsMenu.enabled == true)
            {
                m_StatsMenu.enabled = false;
            }
        }
        //Stats menu
        m_PowerValue.SetText(m_Player.m_AttackPower.ToString());
        m_MaxHealthValue.SetText(m_Player.m_Health.ToString());
        m_ProjectileValue.SetText(m_Player.m_NumberOfProjectile.ToString());
        if(m_Orbital != null)
        {
            m_OrbitalValue.SetText(m_Orbital.m_orbitalData.m_numberOfObject.ToString());
        }

    }

    private void MakeUpgradeVisible(bool isVisible)
    {
        if (isVisible)
        {
            m_UpgradeBackground.enabled = true;
            foreach (Button button in m_UpgradeButtonLists)
            {
                button.enabled = isVisible;
                button.GetComponent<Image>().enabled = isVisible;
                button.GetComponentInChildren<TextMeshProUGUI>().enabled = isVisible;
                //foreach (Image image in m_UpgradeDescriptionLists)
                //{
                //    image.enabled = true;
                //    image.GetComponentInChildren<TextMeshProUGUI>().enabled = true;
                //    m_PassiveUpgrade.GenerateButtonChoice(button, image);
                //}
                m_PassiveUpgrade.GenerateButtonChoice(button,null);
            }

        }

    }

    public void ButtonUpgradeClose()
    {
        m_UpgradeBackground.enabled = false;
        m_UpgradeChoiceIsVisible = false;
        m_UpgradeButton.enabled = false;
        foreach (Button button in m_UpgradeButtonLists)
        {
            
            button.GetComponent<Image>().enabled = false;
            button.GetComponentInChildren<TextMeshProUGUI>().enabled = false;
            button.onClick.RemoveAllListeners();
            
        }
        foreach(Image image in m_UpgradeDescriptionLists)
        {
            image.enabled = false;
            image.GetComponentInChildren<TextMeshProUGUI>().enabled = false;
            
        }
        Time.timeScale = 1;
    }

    public void SetOrbital(OrbitaleSphere component)
    {
        m_Orbital = component;
    }
}
