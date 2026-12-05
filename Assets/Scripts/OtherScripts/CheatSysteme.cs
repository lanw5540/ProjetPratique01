using UnityEngine;
using UnityEngine.InputSystem;

public class CheatSysteme : MonoBehaviour
{
    [Header("Spawn")]
    [SerializeField] private SpawnList m_SpawnList;
    [SerializeField] private GameObject m_BossPrefab;
    [SerializeField] private float m_SpawnDistance = 3f;

    private GameManager m_Game;
    private PlayerBehavior m_Player;
    private bool m_IsImmortal;

    private void Start()
    {
        m_Game = FindFirstObjectByType<GameManager>();
        m_Player = m_Game ? m_Game.m_Player : FindFirstObjectByType<PlayerBehavior>();

        if (!m_SpawnList)
        {
            EnemySpawnerBehavior spawner = FindFirstObjectByType<EnemySpawnerBehavior>();
            if (spawner)
            {
                m_SpawnList = spawner.SpawnList;
            }
        }

        Debug.Log("CheatSysteme pret — touches 1 a 5");
    }

    private void Update()
    {
        if (!m_Game || !m_Player)
        {
            return;
        }

        if (WasPressedThisFrame(Key.Digit1, KeyCode.Alpha1))
        {
            m_Game.AdvanceTime(30f);
            Debug.Log("Cheat: +30 sec (" + m_Game.m_Minute + ":" + m_Game.m_Second.ToString("00") + ")");
        }

        if (WasPressedThisFrame(Key.Digit2, KeyCode.Alpha2))
        {
            SpawnRandomEnemy();
        }

        if (WasPressedThisFrame(Key.Digit3, KeyCode.Alpha3))
        {
            m_Player.ForceLevelUp();
            Debug.Log("Cheat: level up");
        }

        if (WasPressedThisFrame(Key.Digit4, KeyCode.Alpha4))
        {
            ToggleImmortality();
        }

        if (WasPressedThisFrame(Key.Digit5, KeyCode.Alpha5))
        {
            SpawnBoss();
        }
    }

    private static bool WasPressedThisFrame(Key key, KeyCode keyCode)
    {
        if (Keyboard.current != null && Keyboard.current[key].wasPressedThisFrame)
        {
            return true;
        }
        return Input.GetKeyDown(keyCode);
    }

    private void SpawnRandomEnemy()
    {
        if (m_SpawnList == null || m_SpawnList.EnemyList == null || m_SpawnList.EnemyList.Count == 0)
        {
            Debug.LogWarning("Cheat: SpawnList vide ou non assignee");
            return;
        }

        int maxIndex = Mathf.Min(3, m_SpawnList.EnemyList.Count);
        int index = Random.Range(0, maxIndex);
        GameObject prefab = m_SpawnList.EnemyList[index];
        if (!prefab)
        {
            Debug.LogWarning("Cheat: prefab ennemi null a l'index " + index);
            return;
        }

        Vector2 offset = Random.insideUnitCircle.normalized * m_SpawnDistance;
        if (offset == Vector2.zero)
        {
            offset = Vector2.right * m_SpawnDistance;
        }
        Vector3 spawnPos = m_Player.transform.position + (Vector3)offset;
        GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity);

        if (enemy.TryGetComponent(out EnemyBehavior behavior))
        {
            behavior.SetGameManager(m_Game);
        }

        Debug.Log("Cheat: spawn " + prefab.name);
    }

    private void ToggleImmortality()
    {
        m_IsImmortal = !m_IsImmortal;
        m_Player.m_CanDie = !m_IsImmortal;
        m_Player.ChangeCanBeDamage(!m_IsImmortal);

        if (m_IsImmortal)
        {
            m_Player.m_CurrentHealth = m_Player.m_Health;
        }

        Debug.Log("Cheat: immortalite " + (m_IsImmortal ? "ON" : "OFF"));
    }

    private void SpawnBoss()
    {
        if (!m_BossPrefab)
        {
            Debug.LogWarning("Cheat: assigne le prefab Boss dans m_BossPrefab sur CheatSysteme");
            return;
        }

        Vector2 offset = Random.insideUnitCircle.normalized * m_SpawnDistance;
        if (offset == Vector2.zero)
        {
            offset = Vector2.right * m_SpawnDistance;
        }
        Vector3 spawnPos = m_Player.transform.position + (Vector3)offset;
        GameObject boss = Instantiate(m_BossPrefab, spawnPos, Quaternion.identity);
        boss.SetActive(true);
        Debug.Log("Cheat: boss spawn");
    }
}
