
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerBehavior : MonoBehaviour, IBaseStats
{
    public float m_Health { get; set; }
    public float m_CurrentHealth { get; set; }
    public float m_MovementSpeed { get; set; }
    public float m_AttackPower { get; set; } = 1f;
    public float m_AttackSpeed { get; set; }
    public bool m_IsAlive { get; set; }

    public int m_PlayerLevel { get; private set; } = 1;
    public int m_PlayerXP {get ;private set; } = 0;

    public int m_XpForNextLevel { get; private set; } = 4;

    public int m_NumberOfProjectile { get; private set; } = 1;

    public int m_ProjectileDamage { get; private set; } = 1;
    public int m_FireDamage { get; private set; } = 0;
    public void SetNumberOfProjectile() { m_NumberOfProjectile ++; }

    private SpriteRenderer m_Sprite;
    //private Interactable m_IntertableObject;

    //Check pour les 4 clef
    private List<bool> m_KeyCheck = new();
    public bool m_HasAllKey { get; private set; } = false;

   
    public bool m_CanDie { get; set; } = true; //temporaire pour debugguer
    public bool m_CanBeDamaged { get; private set; } = true;

    public Scene m_ActualScene;

    public Action GainLevelCall;

    public PlayerAttack m_playerAttack { get; private set; }
    public PlayerMovement m_playerMovement { get; private set; }

    static public PlayerBehavior Instance;
    private void Awake()
    {
        Instance = this;
        m_Health = 15f;
        m_CurrentHealth = m_Health;
        m_playerAttack = GetComponentInChildren<PlayerAttack>();
        m_playerMovement = GetComponentInChildren<PlayerMovement>();
        m_ActualScene = SceneManager.GetActiveScene();
        m_Sprite = GetComponent<SpriteRenderer>();
    }
    private void Update()
    {
        
        GainLevel();
        Death();

        if(m_CurrentHealth > m_Health)
        {
            m_CurrentHealth = m_Health;
        }
    }
    public void DoDamage(float damageAmount)
    {
       
    }

    public void ReduceLife(int reduceAmount)
    {
        if (m_CanBeDamaged)
        {
            StartCoroutine(HitAnimation());
            m_CurrentHealth -= reduceAmount;

        }
    }
    public void GainHealth()
    {
        m_Health++;
    }
    public void GainPower()
    {
        m_AttackPower++;
    }
    public void GainLevel()
    {
        if(m_PlayerXP>= m_XpForNextLevel)
        {
            
            m_PlayerLevel++;
            m_XpForNextLevel += m_XpForNextLevel;
            m_PlayerXP = 0;
        
            Time.timeScale = 0;
            GainLevelCall.Invoke();
        }
        
    }
    public void ReceiveXP(int xpAmount)
    {
        m_PlayerXP += xpAmount;
    }

    private void Death()
    {
        if (m_CurrentHealth <= 0 && m_CanDie)
        {
            SceneManager.LoadScene(m_ActualScene.name);
        }
    }
    
    public void IncrementFireDamage()
    {
        m_FireDamage++;
    }
    public void IncrementProjectileDamage()
    {
        m_ProjectileDamage++;
    }
    public void AddKey()
    {
        if(m_KeyCheck.Count == 3)
        {
            m_HasAllKey = true;
        }
        else
        {

           m_KeyCheck.Add(true);
        }

    }

    public void ChangeCanBeDamage(bool status) { m_CanBeDamaged = status; }
    public IEnumerator HitAnimation()
    {
        for (int i = 0; i < 3; i++)
        {
            m_Sprite.enabled = false;
            yield return new WaitForSeconds(0.1f);

            m_Sprite.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }

    }
}
