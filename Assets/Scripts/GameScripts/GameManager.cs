using UnityEngine;

public class GameManager : MonoBehaviour
{
    private int m_CurrentGameDuration { get; set; }
    private int m_GameDuration { get; set; } = 1800;

    private float m_Elasped;
    void Start()
    {
        
    }

    
    void FixedUpdate()
    {
        m_Elasped += Time.deltaTime;
        m_CurrentGameDuration = (int)m_Elasped;

        if (m_CurrentGameDuration >= m_GameDuration)
        {
            //Partie fini
        }
    }
}
