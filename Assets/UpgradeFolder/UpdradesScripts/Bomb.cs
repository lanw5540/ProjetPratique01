using UnityEngine;
using System;
using Unity.VisualScripting;
public class Bomb : MonoBehaviour
{
    public Action<int> Explode = (value) => { };

    private int m_BombDamage = 5;
    private float m_DetonationTime = 3f;
    private float m_Elasped;

    private void Update()
    {
        m_Elasped += Time.deltaTime;

        if(m_Elasped >= m_DetonationTime)
        {
            
            Explode.Invoke(m_BombDamage);
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<EnemyBehavior>(out EnemyBehavior component))
        {
            
            Explode += component.ReduceLife;
        }

    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<EnemyBehavior>(out EnemyBehavior component))
        {
            
            Explode -= component.ReduceLife;
        }

    }
}
