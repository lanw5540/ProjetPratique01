using System.Collections;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Drawing;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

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

    private Coroutine m_Coroutine;
    private float m_elapsed;
    private PlayerBehavior m_Player;

    private Animator m_Animator;

    private SpriteRenderer m_Sprite;
    protected void Awake()
    {
        m_CurrentHealth = m_Health;
        m_MovementSpeed = 1.75f;
        m_Player = FindFirstObjectByType<PlayerBehavior>();
     
        m_Animator = GetComponentInChildren<Animator>();
        m_Sprite = GetComponentInChildren<SpriteRenderer>();
    }
    protected void Update()
    {
        Movement(true);
        if (m_CurrentHealth <= 0f)
        {
            Death();
        }



        if (m_IsAttacking)
        {
           m_Animator.SetBool("IsAttacking", true);
          Movement(false);
        }
        else
        {
            m_Animator.SetBool("IsAttacking", false);
            Movement(m_IsMoving);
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
        Vector2 moveDirection = (m_Player.transform.position - gameObject.transform.position).normalized;
        if (isMoving)
        {

            gameObject.GetComponent<Rigidbody2D>().linearVelocity = moveDirection * m_MovementSpeed;

        }
        else
        {
            gameObject.GetComponent<Rigidbody2D>().linearVelocity = moveDirection * 0f;
        }

    }

    public void SetIsAttacking(bool state)
    {
        m_IsAttacking = state;
    }
    public bool GetIsAttacking()
    {
        return m_IsAttacking;
    }
}

