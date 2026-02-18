using UnityEngine;

public class GameManager : MonoBehaviour
{
    public float m_CurrentGameDuration { get; private set; }
    private int m_GameDuration { get; set; } = 1800;

    private float m_Elasped;
    void Start()
    {
        
    }

    
    void Update()
    {
        m_Elasped += Time.deltaTime;
        m_CurrentGameDuration = (int)m_Elasped;

        if (m_CurrentGameDuration >= m_GameDuration)
        {
            //Partie fini
            m_Elasped = 0f;
        }
    }
}
