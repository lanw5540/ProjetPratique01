using UnityEngine;
using System;
public class BaseAttackEffect : MonoBehaviour
{
    private PlayerBehavior m_Player;

    public Action<int> HitBoss;//inverser avec le boss cest le player qui soit sinscrire

    private void Awake()
    {
        
        m_Player = GetComponentInParent<PlayerBehavior>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision != null)
        {
            if (collision.GetComponentInParent<EnemyBehavior>())
            {
                collision.GetComponentInParent<EnemyBehavior>().ReduceLife((int)m_Player.m_AttackPower);
            }
            if (collision.GetComponentInParent<BossBehavior>())
            {
                HitBoss.Invoke((int)m_Player.m_AttackPower);
                //collision.GetComponentInParent<BossBehavior>().ReduceLife((int)m_Player.m_AttackPower);

            }
        }
    }
}
