using UnityEngine;

public class ProjectilePrefabBehavior : MonoBehaviour
{
    [SerializeField] protected float m_ProjectilePower = 1f;
    [SerializeField] protected float m_ProjectileLifeDuration = 0.5f;
    private float m_Elasped;
    void Update()
    {
        m_Elasped += Time.deltaTime;
        if(m_Elasped >= m_ProjectileLifeDuration)
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<EnemyBehavior>())
        {
            //Debug.Log(collision);
            collision.GetComponent<EnemyBehavior>().ReduceLife(m_ProjectilePower);
            Destroy(gameObject);

        }
    }
}
