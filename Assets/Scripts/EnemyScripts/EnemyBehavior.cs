
using System.Collections;
using UnityEngine;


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

    
    
    private bool m_IsAttacking = false;
    //private float m_DelayBeforeNextAttack = 2f; 
    //private bool m_CanAttack = true;
    //private bool m_IsInAttackingRange = false;

    private PlayerBehavior m_Player;

    private Animator m_Animator;

    private SpriteRenderer m_Sprite;

    private Rigidbody2D m_Rigid2D;

    private Coroutine m_coroutine;
    protected void Awake()
    {
        m_CurrentHealth = m_Health;
        m_MovementSpeed = 1.75f;
        m_Player = FindFirstObjectByType<PlayerBehavior>();
        m_Rigid2D = GetComponent<Rigidbody2D>();
        m_Animator = GetComponentInChildren<Animator>();
        m_Sprite = GetComponent<SpriteRenderer>();

       
    }
    
    protected void Update()
    {

        if (m_CurrentHealth <= 0f)
        {
            Death();
        }

        if (m_Sprite !=null)
        {
            if(m_Rigid2D.linearVelocityX < 0)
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

            Movement(false);
        }
        else
        {
            if (m_Animator != null)
            {
                m_Animator.SetBool("IsAttacking", false);
            }
            Movement(m_IsMoving);
        }
    }

    public virtual void DoDamage(float damageAmount)
    {

    }

    public virtual void Death()
    {
        m_IsAlive = false;
        Destroy(gameObject);
        m_Player.ReceiveXP(m_XP);
    }
    public virtual void ReduceLife(int reduceAmount)
    {
        StartCoroutine(HitAnimation());
        m_CurrentHealth -= reduceAmount;
        //Debug.Log(m_CurrentHealth);
    }

    public virtual void Movement(bool isMoving)
    {
        Vector2 moveDirection = (m_Player.transform.position - gameObject.transform.position).normalized;
        if (isMoving)
        {

            m_Rigid2D.linearVelocity = moveDirection * m_MovementSpeed;

        }
        else
        {
            //m_Rigid2D.linearVelocity = Vector2.zero;
             m_Rigid2D.linearVelocity = moveDirection * 0f;
            //Debug.Log("bouge pas");
        }

    }

    public void SetIsAttacking(bool state)
    {
        m_IsAttacking = state;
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
        for (int i = 0; i < 3; i++) 
        {
            m_Sprite.enabled = false;
            yield return new WaitForSeconds(0.1f);

            m_Sprite.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }

    }
   
    
}

