using UnityEngine;

public class OrbitalPrefabBehavior : MonoBehaviour
{
    private float m_rotationsSpeed =0f;
    private float m_newRotZ=0f;
    private PlayerBehavior m_player;
    private int m_damaged;
    float m_radius = 1f;
    //float m_completeTurn =0f;
    private void Awake()
    {
        m_player = FindFirstObjectByType<PlayerBehavior>();
        m_newRotZ = transform.eulerAngles.z;
       
    }
    void Update()
    {
        m_newRotZ += m_rotationsSpeed;
        //m_completeTurn += m_rotationsSpeed;
        float angle = m_newRotZ * Mathf.Deg2Rad;

        Vector3 offset = new Vector3(Mathf.Cos(angle)*m_radius,Mathf.Sin(angle)*m_radius,0f);

        transform.position = m_player.transform.position + offset;

        //if (m_completeTurn >= 360f)
        //{
        //    Destroy(gameObject);
        //    m_completeTurn = 0f;
        //}
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<EnemyBehavior>())
        {
            collision.GetComponent<EnemyBehavior>().ReduceLife(m_damaged);
        }
    }
    public void SetRotationSpeed(float speedValue) {
        m_rotationsSpeed = speedValue;
    }
    public void SetRadius(float radius)
    {
        m_radius = radius;
    }
    public void SetDamage(int amount)
    {
        m_damaged = amount;
    }
}
