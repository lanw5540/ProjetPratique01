using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }
    public float AudioVolume { get; private set; } = 1f;
    public float MusicVolume { get; private set; } = 1f;

    [SerializeField] private AudioSource m_bossSource;
    [SerializeField] private AudioSource m_playerSource;
    [SerializeField] private AudioSource m_backgroundSource;
    [SerializeField] private List<AudioClip> m_audioClip;
    //[SerializeField] private Window AudioSetting;
    //private Window CurrentWindow;
    private Dictionary<string, AudioClip> m_audioClipDict;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(Instance);
            return;
        }

        Instance = this;
        

        AudioVolume = m_playerSource != null ? m_playerSource.volume : 1f;
        MusicVolume = m_backgroundSource != null ? m_backgroundSource.volume : 1f;

        m_audioClipDict = new Dictionary<string, AudioClip>();
        foreach (AudioClip clip in m_audioClip)
        {
            m_audioClipDict[clip.name] = clip;
        }
    }

    public void PlayBossAudio(string name, bool loop = true)
    {
        if (m_audioClipDict.TryGetValue(name, out AudioClip clip))
        {
            m_bossSource.clip = clip;
            m_bossSource.loop = loop;
            m_bossSource.Play();
        }
    }

    public void PlayPlayerAudio(string name, bool loop = false)
    {
        if (m_audioClipDict.TryGetValue(name, out AudioClip clip))
        {
            m_playerSource.clip = clip;
            m_playerSource.loop = loop;
            m_playerSource.Play();
        }
    }
    public void PlayMusic(string name, bool loop = false)
    {
        if (m_audioClipDict.TryGetValue(name, out AudioClip clip))
        {
            m_backgroundSource.clip = clip;
            m_backgroundSource.loop = loop;
            m_backgroundSource.Play();
        }
    }
    public void SetAudioVolume(float value)
    {
        value = Mathf.Clamp01(value);
        AudioVolume = value;
        if (m_bossSource != null) {
            m_bossSource.volume = value;
        }
        m_playerSource.volume = value;
    }
    public void SetMusicVolume(float value)
    {
        value = Mathf.Clamp01(value);
        MusicVolume = value;
        m_backgroundSource.volume = value;
    }

    //public void ToggleWindow()
    //{
    //    if (CurrentWindow == null)
    //    {
    //        CurrentWindow = UIManager.Instance.OpenWindow(AudioSetting);
    //    }
    //    else
    //    {
    //        UIManager.Instance.CloseWindow(CurrentWindow);
    //        CurrentWindow = null;
    //    }
    //}
}
