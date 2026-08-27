using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private PlayerBehavior m_Player;
    private Vector3 m_PlayerPosisiton;
    private Vector3 m_Offset;

    private bool m_startToFollow = true;
    private void Awake()
    {
        if (!m_Player)
        {
            Debug.Log("PLAYER NOT ASSIGN TO CAMERA");
        }
        m_Offset = new Vector3(0, 0, -10);
    }

  
    void Update()
    {
        if (m_startToFollow)
        {
            m_PlayerPosisiton = m_Player.transform.position;
            gameObject.transform.position = m_PlayerPosisiton + m_Offset;

        }
    }
}
