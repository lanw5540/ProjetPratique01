using System.Collections;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
     public bool m_InRange { get; private set; }

    private float m_DelayBeforeNextAttack = 2f;
   
    private bool m_CanAttack = true;
   

    private PlayerBehavior m_Player;
    private EnemyBehavior m_Enemy;

 

    private void Awake()
    {
        m_Player = FindFirstObjectByType<PlayerBehavior>();
        m_Enemy = GetComponentInParent<GoblinBehavior>();
      
    }
  
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerBehavior>())
        {
            Debug.Log("Player toucher");
            m_InRange = true;
            StartCoroutine(BaseEnemyAttack());
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerBehavior>())
        {
            Debug.Log("Player sortie du range");
            m_InRange = false;

        }
    }

    private IEnumerator BaseEnemyAttack()
    {
        while (m_InRange)
        {
            m_Enemy.m_IsAttacking = true;
            m_Player.ReduceLife(m_Enemy.m_AttackPower);
            Debug.Log("le player a perdu de la vie");
            yield return new WaitForSeconds(m_Enemy.m_AttackSpeed);
            m_Enemy.m_IsAttacking = false;
            
        }

    }
}
