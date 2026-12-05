
using System;
using System.Collections;
using UnityEngine;

using Random = UnityEngine.Random;


public class EnemyBehavior : MonoBehaviour, IBaseStats
{

    public float m_Health { get; set; }
    public float m_CurrentHealth { get; set; }
    public float m_MovementSpeed { get; set; }
    public float m_AttackPower { get; set; }
    public float m_AttackSpeed { get; set; }
    public bool m_IsAlive { get; set; }

    [SerializeField] private bool m_IsMoving = true;
    [SerializeField] private int m_XP;

    [SerializeField] private float knockBckForce = 2f;
    private bool m_IsKnockback = false;
    private float m_Knockbacktime = 0.4f;

    //Sound
    [SerializeField] private AudioClip m_HitSound;

    //Drop
    [SerializeField] private GameObject m_ObjectToDrop;
    [SerializeField] private float m_DropChance;
    private float m_DropRandValue;

    private bool m_IsAttacking = false;


    //public PlayerBehavior m_Player { get; private set; }

    private Animator m_Animator;

    private SpriteRenderer m_Sprite;

    private Rigidbody2D m_Rigid2D;

    private Coroutine hitCoroutine;
    private Coroutine deathCoroutine;

    public GameManager m_Game {  get; private set; }


    protected void Awake()
    {

        m_CurrentHealth = m_Health;
        m_MovementSpeed = 1.75f;
        m_Rigid2D = GetComponent<Rigidbody2D>();
        m_Animator = GetComponentInChildren<Animator>();
        m_Sprite = GetComponent<SpriteRenderer>();
        m_DropRandValue = Random.Range(0, 100);

    }

    protected void Update()
    {

        //if (m_CurrentHealth <= 0f)
        //{
        //    Death();
        //}

        if (m_Sprite != null)
        {
            if (m_Rigid2D.linearVelocityX < 0)
            {
                m_Sprite.flipX = true;
            }
            else { m_Sprite.flipX = false; }

        }


        if (m_IsAttacking)
        {
            if (m_Animator != null)
            {
                m_Animator.SetBool("IsAttacking", true);
            }

            if (!m_IsKnockback)
            {
                Movement(false);
            }
        }
        else
        {
            if (m_Animator != null)
            {
                m_Animator.SetBool("IsAttacking", false);
            }
           
            if (!m_IsKnockback)
            {
                Movement(m_IsMoving);
            }
        }
    }

    public virtual void DoDamage(float damageAmount)
    {

    }

    public virtual void Death()
    {
        m_IsAlive = false;
        if(deathCoroutine == null)
        {
            deathCoroutine = StartCoroutine(DeathAnimation());
        }
        PlayerBehavior.Instance.ReceiveXP(m_XP);
        Drop(m_ObjectToDrop);
        Destroy(gameObject);//faire en sorte que le gameobject disparaisse après l'animation de mort. le fait trop rapidement.
    }
    private IEnumerator DeathAnimation()
    {
        m_Animator.SetBool("IsDead", true);
        yield return new WaitForSeconds(0.5f);
        deathCoroutine = null;
        
    }
    public virtual void ReduceLife(int reduceAmount)
    {
        if (m_CurrentHealth <= 0f)
        {
            Death();
        }
        if (m_Game && !m_Game.m_IsPause)
        {
            if(hitCoroutine == null)
            {
                
                hitCoroutine = StartCoroutine(HitAnimation());
            }
            
            
            m_CurrentHealth -= reduceAmount;

            if (SoundManager.Instance)
            {
                SoundManager.Instance.PlayEnnemyClip(m_HitSound);
            }

        }

    }

    public virtual void Movement(bool isMoving)
    {

        Vector2 moveDirection = (PlayerBehavior.Instance.transform.position - gameObject.transform.position).normalized;
        if (m_Game)
        {
            if (isMoving && !m_Game.m_IsPause && !m_IsKnockback)
            {

                m_Rigid2D.linearVelocity = moveDirection * m_MovementSpeed;

            }
            else
            {

                m_Rigid2D.linearVelocity = moveDirection * 0f;

            }
        }




    }

    public void SetIsAttacking(bool state)
    {
        if(m_Game && !m_Game.m_IsPause)
        {
            m_IsAttacking = state;
        }
    }
    public void SetIsMoving(bool state)
    {
        m_IsMoving = state;
    }
    public bool GetIsAttacking()
    {
        return m_IsAttacking;
    }

    public IEnumerator HitAnimation()
    {
        StartCoroutine(Knockback());
        m_Animator.SetBool("IsGettingHit", true);
       
        //blinking effect
        //for (int i = 0; i < 3; i++)
        //{
        //    m_Sprite.enabled = false;
        //    yield return new WaitForSeconds(0.1f);

        //    m_Sprite.enabled = true;
        //    yield return new WaitForSeconds(0.1f);
        //}
        yield return new WaitForSeconds(0.3f);
        m_Animator.SetBool("IsGettingHit", false);
        hitCoroutine = null;
    }
    
    private void Drop(GameObject itemToDrop)
    {
        GameObject DroppedItem = null;
        if (DroppedItem == null && m_DropRandValue <= m_DropChance)
        {
            DroppedItem = Instantiate(itemToDrop, this.transform.position, Quaternion.identity);

        }
    }

    public void SetGameManager(GameManager game)
    {
        m_Game = game;
    }


    private IEnumerator Knockback()
    {
        if (m_IsKnockback)
            yield break;

        m_IsKnockback = true;

        Vector2 knockBackDir = (m_Rigid2D.position - (Vector2)m_Game.m_Player.transform.position).normalized;
        //Un ennemi pile sur le joueur donne une direction nulle
        if (knockBackDir == Vector2.zero)
        {
            knockBackDir = Random.insideUnitCircle.normalized;
        }

        //Remplace la vitesse au lieu d'ajouter une force: sinon la vitesse vers le joueur annule le recul
        m_Rigid2D.linearVelocity = knockBackDir * knockBckForce;

        yield return new WaitForSeconds(m_Knockbacktime);

        m_Rigid2D.linearVelocity = Vector2.zero;

        m_IsKnockback = false;
    }
 

}

