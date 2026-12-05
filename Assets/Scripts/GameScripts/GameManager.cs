using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;

public class GameManager : MonoBehaviour
{
    public bool m_IsPause = false;
    public float m_CurrentGameDuration { get; private set; }
    public int m_GameDuration { get; private set; } = 10;
    public int m_Second { get; private set; }
    public int m_Minute { get; private set; }
    public int m_TotalSeconds => m_Minute * 60 + m_Second;

    private float m_Elasped;

    public bool m_IsBossDefeated { get; private set; } = false;

    public PlayerBehavior m_Player { get; private set; }

    public Torch m_Torch { get; private set; }

    public DoorBehavior m_Door { get; private set; }

    [SerializeField] private GameObject m_Boss;

    public Action<bool> m_onEnding = (value) => { };
 
    private void Awake()
    {
        //Cursor.visible = false;

        m_Player = GetComponentInChildren<PlayerBehavior>();
        m_Torch = GetComponentInChildren<Torch>();
        m_Door = GetComponentInChildren<DoorBehavior>();
        if (m_Boss)
        {
            //m_Boss.SetActive(false);
            m_Boss.GetComponent<BossBehavior>().m_onBossDead += EndGame;

        }
        if (m_Door)
        {
            m_Door.SpawnBoss += SetBossActive;
        }

        if (!GetComponent<CheatSysteme>())
        {
            gameObject.AddComponent<CheatSysteme>();
        }
    }

    private void Start()
    {
        if ( SceneManager.GetActiveScene().name == "Tuto"){
            SoundManager.Instance.PlayMusic("BackgroundMusicDungeon");
        }
        if (SceneManager.GetActiveScene().name == "GameProto"){
            SoundManager.Instance.PlayMusic("castleBackgroundMusic");
        }
    }
    private void OnDestroy()
    {
        if (m_Boss)
        {
            m_Door.SpawnBoss -= SetBossActive;
        }
    }
    void Update()
    {

        if (!m_IsPause)
        {
            m_Elasped += Time.deltaTime;
            m_Second =(int)m_Elasped;
            m_CurrentGameDuration = m_Minute;
            TimerConversion(m_Second);

        }

        if (m_CurrentGameDuration >= m_GameDuration)
        {
            //Partie fini
            EndGame(true);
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

    public void AdvanceTime(float seconds)
    {
        m_Elasped += seconds;
        while (m_Elasped >= 60f)
        {
            m_Minute++;
            m_Elasped -= 60f;
        }
        m_Second = (int)m_Elasped;
        m_CurrentGameDuration = m_Minute;
    }

    private void SetBossActive(bool state)
    {
        m_Boss.SetActive(state);
    }
    private void EndGame(bool state)
    {
        m_onEnding.Invoke(state);
        Time.timeScale = 0;
    }

    public void SetPause(bool state)
    {
        m_IsPause = state;
    }

    public void TogglePause()
    {
        m_IsPause = !m_IsPause;
    }
    private IEnumerator FadeOut()
    {
        yield return null;
    }
}
