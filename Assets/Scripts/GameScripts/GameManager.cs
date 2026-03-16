using UnityEngine;

public class GameManager : MonoBehaviour
{

    public float m_CurrentGameDuration { get; private set; }
    private int m_GameDuration { get; set; } = 5;
    public int m_Second { get; private set; }
    public int m_Minute { get; private set; }

    private float m_Elasped;

    private void Awake()
    {

    }
    void Start()
    {
        
    }

    
    void Update()
    {
        m_Elasped += Time.deltaTime;
        m_Second =(int)m_Elasped;
        m_CurrentGameDuration = m_Minute;
        TimerConversion(m_Second);

        if (m_CurrentGameDuration >= m_GameDuration)
        {
            //Partie fini
           
        }
        
       
    }
    private void TimerConversion(float second)
    {
        if(second >= 60f)
        {
            m_Minute++;
            m_Second = 0;
            m_Elasped = 0;
        }
    }
}
