using System;
using System.Collections;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public bool m_InRange { get; private set; }

    
   

    private PlayerBehavior m_Player;
    private EnemyBehavior m_Enemy;

    private Coroutine m_coroutine;

   

    private void Awake()
    {
        m_Player = FindFirstObjectByType<PlayerBehavior>();
        m_Enemy = GetComponentInParent<EnemyBehavior>();
      
    }
  
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerBehavior>())
        {
           // Debug.Log("Player toucher");
            m_InRange = true;
            if(m_coroutine == null)
            {
                m_coroutine = StartCoroutine(BaseEnemyAttack());

            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerBehavior>())
        {
            //Debug.Log("Player sortie du range");
            m_InRange = false;

        }
    }

    protected virtual IEnumerator BaseEnemyAttack()
    {
        while (m_InRange)
        {
            m_Enemy.SetIsAttacking(true);
            yield return new WaitForSeconds(0.5f);
            m_Player.ReduceLife((int)m_Enemy.m_AttackPower);
            //Debug.Log("le player a perdu de la vie");
            yield return new WaitForSeconds(m_Enemy.m_AttackSpeed);
            m_Enemy.SetIsAttacking(false);
            m_coroutine = null;
        }

    }
}
