using UnityEngine;

public class FireBallPrefabBehavior : MonoBehaviour
{
    [SerializeField] private float m_FireBallPower = 1f;
    [SerializeField] private float m_ProjectileLifeDuration = 0.3f;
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
            Debug.Log(collision);
            collision.GetComponent<EnemyBehavior>().ReduceLife(m_FireBallPower);
            Destroy(gameObject);

        }
    }
}
