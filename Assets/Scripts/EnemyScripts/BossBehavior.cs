using UnityEngine;
using System;
using System.Collections;
public class BossBehavior : MonoBehaviour
{
    [SerializeField] public SO_EnemyData m_BossData;

    public PlayerBehavior m_Player { private set; get; }

    private Rigidbody2D m_Rigid2D;

    public Animator m_Animator;

    private SpriteRenderer m_Sprite;

    [SerializeField] private bool m_IsMoving = true;
    private void Awake()
    {
        m_BossData._currHealth = m_BossData._health;
        m_Player = FindFirstObjectByType<PlayerBehavior>();
        m_Rigid2D = GetComponent<Rigidbody2D>();
        m_Sprite = GetComponent<SpriteRenderer>();
        m_Animator = GetComponent<Animator>();
        if (m_Player)
        {
            m_Player.GetComponentInChildren<BaseAttackEffect>().HitBoss += ReduceLife;
        }
    }
    private void OnDestroy()
    {
        if (m_Player)
        {
            m_Player.GetComponentInChildren<BaseAttackEffect>().HitBoss -= ReduceLife;
        }
    }
    private void Update()
    {
        Movement(m_IsMoving);
        
    }
    public void ReduceLife(int amount) {
        StartCoroutine(HitAnimation());
        m_BossData._currHealth -= amount;
        Death();
    }

    private void Movement(bool status){

        Vector2 moveDirection = (m_Player.transform.position - gameObject.transform.position).normalized;
        if (status)
        {
            m_Rigid2D.linearVelocity = moveDirection * m_BossData.m_MovementSpeed;
        }
        else
        {
            m_Rigid2D.linearVelocity = moveDirection * 0f;
        }
    }

    private void Death()
    {
        if(m_BossData._currHealth <= 0)
        {
            Destroy(gameObject);
        }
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
