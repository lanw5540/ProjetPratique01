using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private PlayerBehavior m_Player;
    private Vector3 m_PlayerPosisiton;
    private Vector3 m_Offset;
    private void Awake()
    {
        m_Player = FindFirstObjectByType<PlayerBehavior>();
        m_Offset = new Vector3(0, 0, -10);
    }

  
    void Update()
    {
        m_PlayerPosisiton = m_Player.transform.position;
        gameObject.transform.position = m_PlayerPosisiton + m_Offset;
    }
}
