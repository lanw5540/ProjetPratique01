using System.Collections;
using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Drawing;
using UnityEngine;
using UnityEngine.Rendering;

public class EnemyBehavior : MonoBehaviour, IBaseStats
{
    private const string ATTACKING = "GoblinAttack";
    public float m_Health { get; set; }
    public float m_CurrentHealth { get; set; }
    public float m_MovementSpeed { get; set; }
    public float m_AttackPower { get; set; }
    public float m_AttackSpeed { get; set; }
    public bool m_IsAlive { get; set; }

    [SerializeField]private bool m_IsMoving = true;
    [SerializeField] private int m_XP;  

    private EnemyAttack m_EnemyAttack;
    private float m_DelayBeforeNextAttack = 2f; 
    private bool m_IsAttacking = false;
    private bool m_CanAttack = true;
    private bool m_IsInAttackingRange = false;

    private Coroutine m_Coroutine;
    private float m_elapsed;
    private PlayerBehavior m_Player;

    private Animator m_Animator;

    protected void Awake()
    {
        m_CurrentHealth = m_Health;
        m_MovementSpeed = 1.75f;
        m_Player = FindFirstObjectByType<PlayerBehavior>();
        m_EnemyAttack = GetComponentInChildren<EnemyAttack>();
    }
    protected void Update()
    {
       

        m_IsInAttackingRange = m_EnemyAttack.m_InRange;
       
        
        if (m_CanAttack)
        {
            m_elapsed += Time.deltaTime;
            if (m_elapsed >= m_AttackSpeed)
            {
                m_Coroutine = StartCoroutine(Attack());
                m_elapsed = 0;
                m_Coroutine = null;
            }
            //Debug.Log("goblin couroutines");


        }
        
        Movement(m_IsMoving);
        if (m_CurrentHealth <= 0f)
        {
            Death();
        }
    }

    public virtual void DoDamage(float damageAmount)
    {
        
    }

    public virtual void Death()
    {
        Destroy(gameObject);
        m_Player.ReceiveXP(m_XP);
    }
    public virtual void ReduceLife(float reduceAmount)
    {
        m_CurrentHealth -= reduceAmount;
        Debug.Log(m_CurrentHealth);
    }

    public virtual void Movement(bool isMoving)
    {
        if (isMoving)
        {
            Vector2 moveDirection = (m_Player.transform.position - gameObject.transform.position).normalized;

            gameObject.GetComponent<Rigidbody2D>().linearVelocity = moveDirection * m_MovementSpeed;

        }

    }

    private IEnumerator Attack()
    {
        if (m_IsInAttackingRange)
        {
            m_CanAttack = false;
            m_IsMoving = false;
            m_IsAttacking = true;
            DoDamage(m_AttackPower);
            Debug.Log("DoDamage est appeler");
           // m_Animator.SetBool(ATTACKING, m_IsAttacking);
            // m_AttackCollider.enabled = true;
            yield return new WaitForSeconds(m_AttackSpeed);
            m_IsAttacking = false;
            m_IsMoving = true;
            // m_Animator.SetBool(ATTACKING, m_IsAttacking);
            // m_AttackCollider.enabled = false;
            yield return new WaitForSeconds(m_DelayBeforeNextAttack);
            m_CanAttack = true;


        }
    }

}

