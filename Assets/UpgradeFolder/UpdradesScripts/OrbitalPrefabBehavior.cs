using UnityEngine;

public class OrbitalPrefabBehavior : MonoBehaviour
{
    private float m_rotationsSpeed =0f;
    private float m_newRotZ=0f;
    private PlayerBehavior m_player;
    private int m_damaged;
    float m_radius = 1f;
    float m_Yoffset = 0.8f;
    private void Awake()
    {
        m_player = PlayerBehavior.Instance;
        m_newRotZ = transform.eulerAngles.z;
       
    }
    void Update()
    {
        m_newRotZ += m_rotationsSpeed;

        float angle = m_newRotZ * Mathf.Deg2Rad;

        Vector3 offset = new Vector3(Mathf.Cos(angle)*m_radius,Mathf.Sin(angle)*m_radius,0f);

        transform.position =new Vector3(0, m_Yoffset, 0) + m_player.transform.position + offset;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<EnemyBehavior>())
        {
            collision.GetComponent<EnemyBehavior>().ReduceLife(m_damaged);
        }
        if(collision.TryGetComponent<BossBehavior>(out BossBehavior boss))
        {
            boss.ReduceLife(m_damaged);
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

    public void SetRotStart(float rot)
    {
        m_newRotZ = rot;
    }
    public float GetRotation()
    {
        return m_newRotZ;
    }
}
