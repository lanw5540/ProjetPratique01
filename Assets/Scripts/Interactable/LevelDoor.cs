using System.Collections.Generic;
using UnityEngine;

public class LevelDoor : MonoBehaviour
{
    [SerializeField] private List<LeverBehavior> m_Levers;
    [SerializeField] private GameObject m_Boss;
    [SerializeField] private Transform m_BossSpawnPoint;
    [SerializeField] private Sprite m_OpenSprite;
    [SerializeField] private string m_NextSceneName;
    [SerializeField] private float m_FadeDuration = 1.5f;

    private SpriteRenderer m_Sprite;
    private GameManager m_Game;
    private BossBehavior m_BossBehavior;
    private int m_ActivatedCount;
    private int m_RequiredLevers;
    private bool m_BossSpawned;
    private bool m_IsOpen;

    private void Start()
    {
        m_Sprite = GetComponent<SpriteRenderer>();
        m_Game = GetComponentInParent<GameManager>();

        foreach (LeverBehavior lever in m_Levers)
        {
            if (lever)
            {
                m_RequiredLevers++;
                lever.m_IsActivated += OnLeverActivated;
            }
        }

        if (m_RequiredLevers == 0)
        {
            Debug.LogWarning("LevelDoor: aucun levier assigne", this);
        }
        if (!m_Boss)
        {
            Debug.LogWarning("LevelDoor: aucun prefab de boss assigne", this);
        }
    }

    private void OnDestroy()
    {
        UnsubscribeLevers();
        UnsubscribeBoss();
    }

    private void UnsubscribeLevers()
    {
        if (m_Levers == null)
        {
            return;
        }

        foreach (LeverBehavior lever in m_Levers)
        {
            if (lever)
            {
                lever.m_IsActivated -= OnLeverActivated;
            }
        }
    }

    private void UnsubscribeBoss()
    {
        if (m_BossBehavior)
        {
            m_BossBehavior.m_onBossDead -= OnBossDead;
        }
    }

    private void OnLeverActivated()
    {
        m_ActivatedCount++;
        Debug.Log("LevelDoor: levier active (" + m_ActivatedCount + "/" + m_RequiredLevers + ")");

        if (!m_BossSpawned && m_ActivatedCount >= m_RequiredLevers)
        {
            SpawnBoss();
        }
    }

    private void SpawnBoss()
    {
        m_BossSpawned = true;
        UnsubscribeLevers();

        if (!m_Boss)
        {
            Debug.LogWarning("LevelDoor: impossible de spawner le boss, prefab manquant", this);
            return;
        }

        
        Vector3 spawnPos = m_BossSpawnPoint ? m_BossSpawnPoint.position : transform.position;
        GameObject bossInstance = Instantiate(m_Boss, spawnPos, Quaternion.identity);
        bossInstance.SetActive(true);

        m_BossBehavior = bossInstance.GetComponent<BossBehavior>();
        if (m_BossBehavior)
        {
            m_BossBehavior.m_onBossDead += OnBossDead;
        }
        else
        {
            Debug.LogWarning("LevelDoor: le prefab de boss n'a pas de BossBehavior", m_Boss);
        }
    }

    private void OnBossDead(bool _)
    {
        UnsubscribeBoss();
        OpenDoor();
    }

    private void OpenDoor()
    {
        if (m_IsOpen)
        {
            return;
        }
        m_IsOpen = true;

        if (m_Sprite)
        {
            m_Sprite.sprite = m_OpenSprite;
        }

        if (!string.IsNullOrEmpty(m_NextSceneName))
        {
            if (m_Game)
            {
                m_Game.SetPause(true);
            }
            SceneFader.FadeToScene(m_NextSceneName, m_FadeDuration);
        }
    }
}
