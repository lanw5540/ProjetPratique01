using UnityEngine;
using UnityEngine.Windows;

public class GameManager : MonoBehaviour
{

    public float m_CurrentGameDuration { get; private set; }
    public int m_GameDuration { get; private set; } = 5;
    public int m_Second { get; private set; }
    public int m_Minute { get; private set; }

    private float m_Elasped;

    public bool m_IsBossDefeated { get; private set; } = false;

    public PlayerBehavior m_Player { get; private set; }

    public Torch m_Torch { get; private set; }

    private void Awake()
    {
        m_Player = GetComponentInChildren<PlayerBehavior>();
        m_Torch = GetComponentInChildren<Torch>();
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
        if (UnityEngine.Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();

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
