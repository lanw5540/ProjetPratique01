using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnerBehavior : MonoBehaviour
{
    [SerializeField] private List<GameObject> m_EnemyPrefabList;
    private PlayerBehavior m_Player;
    private Vector2 m_PlayerPosition;
    private Vector2 m_RandomSpawningPoint;
    private int m_NumberOfEnemyToSpawn = 5;
    private float m_SpawnRadius = 10f;
    private float m_DistanceToPlayer =7f;
    private float m_Elasped;
    private float m_SpawningCooldown = 5;
    public void Awake()
    {
        m_Player = FindFirstObjectByType<PlayerBehavior>();
        m_PlayerPosition = m_Player.transform.position;
        m_RandomSpawningPoint = m_PlayerPosition + (Random.insideUnitCircle * m_SpawnRadius);
    }
    private void Start()
    {
        
        
    }

    private void Update()
    {
        m_Elasped += Time.deltaTime;
        m_PlayerPosition = m_Player.transform.position;
        m_RandomSpawningPoint = m_PlayerPosition + (Random.insideUnitCircle * m_SpawnRadius);
        if ((m_PlayerPosition - m_RandomSpawningPoint).magnitude <= m_DistanceToPlayer)
        {
            m_RandomSpawningPoint = m_PlayerPosition + (Random.insideUnitCircle * m_SpawnRadius);
        }
        if (m_Elasped >= m_SpawningCooldown)
        {
            SpawnEnemy(m_EnemyPrefabList[0], m_RandomSpawningPoint, m_NumberOfEnemyToSpawn);
            m_Elasped = 0;
        }
    }
    


    private void SpawnEnemy(GameObject enemy,Vector2 position,int numberToSpawn)
    {
        Vector2 offset = new Vector2(1, 1);
        for(int i = 0; i< numberToSpawn; i++)
        {
            GameObject newEnemy = Instantiate(enemy, position + offset, Quaternion.identity);
            offset += new Vector2 (1,0);
        }

    }
}
