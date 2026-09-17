
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;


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

    
    

    //Drop
    [SerializeField] private GameObject m_ObjectToDrop;
    [SerializeField] private float m_DropChance;
    private float m_DropRandValue;

    private bool m_IsAttacking = false;


    //public PlayerBehavior m_Player { get; private set; }

    private Animator m_Animator;

    private SpriteRenderer m_Sprite;

    private Rigidbody2D m_Rigid2D;

    private Coroutine m_coroutine;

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

        if (m_CurrentHealth <= 0f)
        {
            Death();
        }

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
        
        PlayerBehavior.Instance.ReceiveXP(m_XP);
        Drop(m_ObjectToDrop);
        Destroy(gameObject);
    }
    public virtual void ReduceLife(int reduceAmount)
    {
        if(m_Game && !m_Game.m_IsPause)
        {
            StartCoroutine(HitAnimation());
            m_CurrentHealth -= reduceAmount;

        }

    }

    public virtual void Movement(bool isMoving)
    {

        Vector2 moveDirection = (PlayerBehavior.Instance.transform.position - gameObject.transform.position).normalized;
        if (m_Game)
        {
            if (isMoving && !m_Game.m_IsPause)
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
        for (int i = 0; i < 3; i++)
        {
            m_Sprite.enabled = false;
            yield return new WaitForSeconds(0.1f);

            m_Sprite.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }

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



    //public void SetPlayerRef(PlayerBehavior player)
    //{
    //    m_Player = player;
    //}

}

