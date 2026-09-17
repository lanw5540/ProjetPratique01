using UnityEditor.UI;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private PlayerBehavior m_Player;
    private Vector3 m_PlayerPosisiton;
    private Vector3 m_Offset;

    private bool m_startToFollow = true;

    [SerializeField] GameObject m_BoundModel;
    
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
            TargetToFollow(m_Player.transform.position);
        }
        
    }
    public void TargetToFollow(Vector3 target)
    {
        gameObject.transform.position = target + m_Offset;
    }
}
