
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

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

    [Header("Death")]
    [SerializeField] private float m_DeathAnimDuration = 1f;
    [SerializeField] private float m_DeathFadeDuration = 1.5f;
    [SerializeField] private string m_DeathSceneName = "DeathScene";

    private GameManager m_Game;
    private Animator m_Animator;
    private bool m_IsDying;

    private void Awake()
    {
        Instance = this;
        m_Game = GetComponentInParent<GameManager>();
        m_Health = 15f;
        m_CurrentHealth = m_Health;
        m_playerAttack = GetComponentInChildren<PlayerAttack>();
        m_playerMovement = GetComponentInChildren<PlayerMovement>();
        m_ActualScene = SceneManager.GetActiveScene();
        m_Sprite = GetComponent<SpriteRenderer>();
        m_Animator = GetComponent<Animator>();
       // m_playerAttack.HasAttack += Throw;
    }
    private void OnDestroy()
    {
       // m_playerAttack.HasAttack -= Throw;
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
            m_PlayerXP -= m_XpForNextLevel;
            m_XpForNextLevel += m_XpForNextLevel;

            m_Game.SetPause(true);
            GainLevelCall.Invoke();
            SoundManager.Instance.PlayPlayerAudio("levelUp");
        }
        
    }

    public void ForceLevelUp()
    {
        m_PlayerXP = m_XpForNextLevel;
        GainLevel();
    }
    public void ReceiveXP(int xpAmount)
    {
        m_PlayerXP += xpAmount;
    }

    private void Death()
    {
        if (m_IsDying || m_CurrentHealth > 0f || !m_CanDie)
        {
            return;
        }
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        m_IsDying = true;
        m_CanDie = false;
        m_CanBeDamaged = false;
        m_Game.SetPause(true);
        Time.timeScale = 1f;

        if (m_Animator)
        {
            m_Animator.SetTrigger("Death");
        }

        yield return new WaitForSecondsRealtime(m_DeathAnimDuration);
        SceneFader.FadeToScene(m_DeathSceneName, m_DeathFadeDuration);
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

    private void Throw(GameObject projectile)
    {
        float incrementationAngle = 20f;

        Vector2 baseDirection = (this.transform.position - transform.position).normalized;

        float startingAngle = -incrementationAngle * (m_NumberOfProjectile - 1) / 2f;
        for (int i = 0; i < m_NumberOfProjectile; i++)
        {
            float angle = startingAngle + incrementationAngle * i;

            Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
            Vector2 shotDirection = rotation * baseDirection;

            GameObject newProjectile = Instantiate(projectile, this.transform.position, rotation);
           
            newProjectile.GetComponent<Rigidbody2D>().AddForce(shotDirection * 2f, ForceMode2D.Impulse);
            //newProjectile.GetComponent<Rigidbody2D>().AddForce(new Vector2 (m_playerMovement.GetFacingDirectionFloat(),0) *2f, ForceMode2D.Impulse);
        }
    }

    public void ChangeCanBeDamage(bool status) { m_CanBeDamaged = status; }
    public IEnumerator HitAnimation()
    {
        SoundManager.Instance.PlayPlayerAudio("GettingHit");
        for (int i = 0; i < 3; i++)
        {
            m_Sprite.enabled = false;
            yield return new WaitForSeconds(0.1f);

            m_Sprite.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }

    }
}
