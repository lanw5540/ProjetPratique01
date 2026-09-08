using UnityEngine;

public class OrbitalesBehavior : MonoBehaviour
{
    Transform centerOfrot;
    float rotationSpeed;
    Vector2 startingPosition;
    public float m_newRotZ = 0f;
    private float m_rotationsSpeed = 0.2f;
    float m_radius = 1f;
    float m_Yoffset = 0.8f;
    private PlayerBehavior m_player;
    private void Start()
    {
        m_player = FindAnyObjectByType<PlayerBehavior>();

        
    }
    void Update()
    {
        m_newRotZ += m_rotationsSpeed;

        float angle = m_newRotZ * Mathf.Deg2Rad;

        Vector3 offset = new Vector3(Mathf.Cos(angle) * m_radius, Mathf.Sin(angle) * m_radius, 0f);

        transform.position = new Vector3(0, m_Yoffset, 0) + m_player.transform.position + offset;

    }


}
