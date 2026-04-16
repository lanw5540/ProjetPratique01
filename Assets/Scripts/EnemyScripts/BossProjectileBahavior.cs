using Unity.VisualScripting;
using UnityEngine;

public class BossProjectileBahavior : MonoBehaviour
{
    private float m_Elasped;
    private float m_LifeTime =5f;
    private int m_DamageAmount;
    private void Update()
    {
        m_Elasped += Time.deltaTime;
        if(m_Elasped>= m_LifeTime)
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerBehavior>())
        {
            collision.GetComponent<PlayerBehavior>().ReduceLife(m_DamageAmount);
            Destroy(gameObject);
        }
    }

    public void SetDamage(int value) { m_DamageAmount = value; }
}
