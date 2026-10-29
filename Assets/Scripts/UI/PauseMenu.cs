using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject m_MenuRoot;

    [Header("Sliders")]
    [SerializeField] private Slider m_MusicSlider;
    [SerializeField] private Slider m_SFXSlider;

    [Header("Buttons")]
    [SerializeField] private Button m_ResumeButton;
    [SerializeField] private Button m_RestartButton;
    [SerializeField] private Button m_QuitButton;
    [SerializeField] private string m_MainMenuSceneName = "MainMenu";

    private GameManager m_Game;
    private bool m_IsOpen = false;
    
    private bool m_WasPausedBefore;
    private float m_TimeScaleBefore = 1f;


    private void Start()
    {
        m_Game = GetComponentInParent<GameManager>();
        m_ResumeButton.onClick.AddListener(Resume);
        m_RestartButton.onClick.AddListener(Restart);
        m_QuitButton.onClick.AddListener(Quit);

        m_MusicSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        m_SFXSlider.onValueChanged.AddListener(OnSFXVolumeChanged);

        m_MenuRoot.SetActive(false);
        if (SoundManager.Instance)
        {
            m_MusicSlider.SetValueWithoutNotify(SoundManager.Instance.MusicVolume);
            m_SFXSlider.SetValueWithoutNotify(SoundManager.Instance.AudioVolume);
        }
    }

    private void OnDestroy()
    {
        m_ResumeButton.onClick.RemoveListener(Resume);
        m_RestartButton.onClick.RemoveListener(Restart);
        m_QuitButton.onClick.RemoveListener(Quit);

        m_MusicSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
        m_SFXSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (m_IsOpen)
            {
                Resume();
            }
            else
            {
                Open();
            }
        }
    }

    private void Open()
    {
        m_IsOpen = true;
        m_WasPausedBefore = m_Game.m_IsPause;
        m_TimeScaleBefore = Time.timeScale;

        m_Game.SetPause(true);
        Time.timeScale = 0f;
        m_MenuRoot.SetActive(true);
    }

    public void Resume()
    {
        m_IsOpen = false;
        m_MenuRoot.SetActive(false);

        Time.timeScale = m_TimeScaleBefore;
        m_Game.SetPause(m_WasPausedBefore);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Quit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(m_MainMenuSceneName);
    }

    private void OnMusicVolumeChanged(float value)
    {
        if (SoundManager.Instance)
        {
            SoundManager.Instance.SetMusicVolume(value);
        }
    }

    private void OnSFXVolumeChanged(float value)
    {
        if (SoundManager.Instance)
        {
            SoundManager.Instance.SetAudioVolume(value);
        }
    }
}
