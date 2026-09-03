using System.Collections;
using UnityEngine;

public class EnemyRangeAttack : MonoBehaviour
{
    public bool m_InRange { get; private set; }

    private EnemyBehavior m_Enemy;
    float m_ElapsedAttack;
    private void Awake()
    {
        m_Enemy = GetComponentInParent<BatBehavior>();

    }
    private void Update()
    {
        
        if (m_InRange && m_Enemy.m_Game && !m_Enemy.m_Game.m_IsPause)
        {
            m_Enemy.Movement(false);
           // Debug.Log("PlayerInRange");
            m_ElapsedAttack += Time.deltaTime;
            if (m_ElapsedAttack >= m_Enemy.m_AttackSpeed)
            {
                m_Enemy.SetIsAttacking(true);
                //Debug.Log("EnemyAttack");
                m_ElapsedAttack = 0f;
            }
            else { m_Enemy.SetIsAttacking(false); }
        }
        else { m_Enemy.Movement(true); }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerBehavior>())
        {
            m_InRange = true;
        }

    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerBehavior>())
        {
            m_InRange = false;

        }
    }

}
