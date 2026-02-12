using UnityEngine;

public class BaseAttackEffect : MonoBehaviour
{
    private PlayerBehavior m_Player;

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
                //Debug.Log("ta toucher un ennemy");
                //Debug.Log(collision);
                collision.GetComponentInParent<EnemyBehavior>().ReduceLife(m_Player.m_AttackPower);
            }

        }
    }
}
