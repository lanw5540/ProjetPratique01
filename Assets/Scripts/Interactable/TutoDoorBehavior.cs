using UnityEngine;

public class TutoDoorBehavior : MonoBehaviour
{
    [SerializeField] LeverBehavior m_leverToOpen;
    [SerializeField] Sprite m_newSprite;
    [SerializeField] private string m_NextSceneName = "GameProto";
    [SerializeField] private float m_FadeDuration = 1.5f;
    private SpriteRenderer m_sprite;
    private GameManager m_Game;

    private void Start()
    {
        m_sprite = GetComponent<SpriteRenderer>();
        m_Game = FindFirstObjectByType<GameManager>();
        m_leverToOpen.m_IsActivated += OpenDoor;
    }

    private void OnDestroy()
    {
        if (m_leverToOpen)
        {
            m_leverToOpen.m_IsActivated -= OpenDoor;
        }
    }

    private void OpenDoor()
    {
        m_sprite.sprite = null;
        if (m_Game)
        {
            m_Game.SetPause(true);
        }
        SceneFader.FadeToScene(m_NextSceneName, m_FadeDuration);
    }


}
