using NUnit.Framework;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.VisualScripting;
using System;


public class UI_Manager : MonoBehaviour
{

    private PlayerBehavior m_Player;
    private GameManager m_Game;
    private PassiveUpgrade m_PassiveUpgrade;
    // private bool m_IsActive = false;
    [Header("UI Component")]
    [SerializeField] private Slider m_XpBar;
    [SerializeField] private Slider m_HealthBar;

    [SerializeField] private TextMeshProUGUI m_LevelText;
    [SerializeField] private TextMeshProUGUI m_GameTimerMinute;
    [SerializeField] private TextMeshProUGUI m_GameTimerSecond;

   // [SerializeField] private Image m_ButtonBlocker;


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
    [SerializeField] private float m_UpgradeFadeDuration = 0.5f;
    private Coroutine m_UpgradeFadeCoroutine;
    private float m_UpgradeBackgroundAlpha;

    private Button m_PrefabButton;

    public bool m_UpgradeChoiceIsVisible = false;
    private int m_PendingLevelUps = 0;

    private OrbitaleSphere m_Orbital;

    //private Coroutine m_Coroutine;
    [SerializeField] GameObject m_EndWindow;

    public Action UpgradeMenuIsOpen;
    private void Awake()
    {
        m_Game = GetComponentInParent<GameManager>();
        m_Player = m_Game.GetComponentInChildren<PlayerBehavior>();
        m_PassiveUpgrade = m_Game.GetComponentInChildren<PassiveUpgrade>();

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
        m_UpgradeBackgroundAlpha = m_UpgradeBackground.color.a;
        ButtonUpgradeClose();
        m_Player.GainLevelCall += MakeUpgradeVisible;

  

        m_EndWindow.SetActive(false);

        m_Game.m_onEnding += SetEndWindow;
    }
    private void OnDestroy()
    {
        m_Player.GainLevelCall -= MakeUpgradeVisible;
        m_Game.m_onEnding -= SetEndWindow;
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


        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (m_StatsMenu.enabled == false)
            {
                m_StatsMenu.enabled = true;
            }
            else if (m_StatsMenu.enabled == true)
            {
                m_StatsMenu.enabled = false;
            }
        }
        //Stats menu
        if (m_StatsMenu != null)
        {
            m_PowerValue.SetText(m_Player.m_AttackPower.ToString());
            m_MaxHealthValue.SetText(m_Player.m_Health.ToString());
            m_ProjectileValue.SetText(m_Player.m_NumberOfProjectile.ToString());
            if (m_Orbital != null)
            {
                m_OrbitalValue.SetText(m_Orbital.m_orbitalData.m_numberOfObject.ToString());
            }

        }

    }


    private void MakeUpgradeVisible()
    {
        //Un 2e niveau gagne pendant que le menu est ouvert attend son tour
        if (m_UpgradeChoiceIsVisible)
        {
            m_PendingLevelUps++;
            return;
        }
        m_UpgradeChoiceIsVisible = true;

        m_UpgradeBackground.enabled = true;
        foreach (Button button in m_UpgradeButtonLists)
        {
            //button.enabled = true;
            
            button.GetComponent<Image>().enabled = true;
            button.GetComponentInChildren<TextMeshProUGUI>().enabled = true;

            var description = button.transform.Find("Description");

            Image descriptionImage = description.GetComponent<Image>();
            descriptionImage.enabled = true;
            description.GetComponentInChildren<TextMeshProUGUI>().enabled = true;

            m_PassiveUpgrade.GenerateButtonChoice(button, descriptionImage);

            
        }
        //Cursor.visible = true;

        if (m_UpgradeFadeCoroutine != null)
        {
            StopCoroutine(m_UpgradeFadeCoroutine);
        }
        m_UpgradeFadeCoroutine = StartCoroutine(FadeInUpgrade());
    }

    private CanvasGroup GetButtonCanvasGroup(Button button)
    {
        if (!button.TryGetComponent(out CanvasGroup group))
        {
            group = button.gameObject.AddComponent<CanvasGroup>();
        }
        return group;
    }

    private void SetUpgradeFade(float t, bool canClick)
    {
        Color backgroundColor = m_UpgradeBackground.color;
        backgroundColor.a = m_UpgradeBackgroundAlpha * t;
        m_UpgradeBackground.color = backgroundColor;

        foreach (Button button in m_UpgradeButtonLists)
        {
            CanvasGroup group = GetButtonCanvasGroup(button);
            group.alpha = t;
            group.blocksRaycasts = canClick;
        }
    }

    private IEnumerator FadeInUpgrade()
    {
        float elapsed = 0f;
        SetUpgradeFade(0f, false);

        //Unscaled: le jeu peut mettre Time.timeScale a 0 pendant la pause
        while (elapsed < m_UpgradeFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            SetUpgradeFade(Mathf.Clamp01(elapsed / m_UpgradeFadeDuration), false);
            yield return null;
        }

        SetUpgradeFade(1f, true);
        m_UpgradeFadeCoroutine = null;
    }

    
    public void ButtonUpgradeClose()
    {
        if (m_UpgradeFadeCoroutine != null)
        {
            StopCoroutine(m_UpgradeFadeCoroutine);
            m_UpgradeFadeCoroutine = null;
        }
        m_UpgradeBackground.enabled = false;
        m_UpgradeChoiceIsVisible = false;
        //m_UpgradeButton.enabled = false;
        foreach (Button button in m_UpgradeButtonLists)
        {

            button.GetComponent<Image>().enabled = false;
            button.GetComponentInChildren<TextMeshProUGUI>().enabled = false;
            button.onClick.RemoveAllListeners();
            var description = button.transform.Find("Description");

            Image descriptionImage = description.GetComponent<Image>();
            descriptionImage.enabled = false;
            description.GetComponentInChildren<TextMeshProUGUI>().enabled = false;

        }
        //Cursor.visible = false;
        if (m_PendingLevelUps > 0)
        {
            m_PendingLevelUps--;
            StartCoroutine(OpenNextLevelUp());
            return;
        }
        m_Game.SetPause(false);
        //Time.timeScale = 1;
    }

    private IEnumerator OpenNextLevelUp()
    {
        
        yield return null;
        MakeUpgradeVisible();
    }

    public void SetOrbital(OrbitaleSphere component)
    {
        m_Orbital = component;
    }

    private void SetEndWindow(bool state)
    {
        m_EndWindow.SetActive(state);
    }

}