using UnityEngine;

public class ProjectilePrefabBehavior : MonoBehaviour
{
    public int m_ProjectilePower { get; private set; } = 1;
    private PlayerBehavior m_player;
    [SerializeField] protected float m_ProjectileLifeDuration = 0.5f;
    private float m_Elasped;

    private void Awake()
    {
        m_player = FindFirstObjectByType<PlayerBehavior>();
        m_ProjectilePower = m_player.m_ProjectileDamage + m_player.m_FireDamage;
    }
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
            collision.GetComponent<EnemyBehavior>().ReduceLife(m_ProjectilePower + PlayerBehavior.Instance.m_FireDamage);
            Destroy(gameObject);

        }
    }
}
