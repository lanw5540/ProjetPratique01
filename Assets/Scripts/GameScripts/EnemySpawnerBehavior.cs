using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

enum EnnemyType
{
    Goblin,
    Bat,
    Mushroom,
    Boss
}
public class EnemySpawnerBehavior : MonoBehaviour
{
    [SerializeField] SpawnList m_SpawnList;
    public SpawnList SpawnList => m_SpawnList;
    
    private PlayerBehavior m_Player;
    private Vector2 m_PlayerPosition;
    private Vector2 m_RandomSpawningPoint;
    [SerializeField] private int m_NumberOfEnemyToSpawn = 2;
    [SerializeField] private int m_DifficultyMultipliyer = 2;
    [SerializeField] private float m_SpawnRadius = 10f;
    [SerializeField] private float m_DistanceToPlayer = 7f;
    private float m_Elasped;
    [SerializeField] private float m_SpawningCooldown = 10f;

    private GameManager m_Game;

    //Pour Debugger
    public bool m_SpawnerIsActive { get; set; } = true;
    
    private void Start()
    {
        m_Game = GetComponentInParent<GameManager>();
        m_Player = m_Game.m_Player;
        m_PlayerPosition = m_Player.transform.position;
        m_RandomSpawningPoint = m_PlayerPosition + (Random.insideUnitCircle * m_SpawnRadius);
    }

    private void Update()
    {
        if(m_SpawnerIsActive && !m_Game.m_IsPause && SceneManager.GetActiveScene().name == "Tuto")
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
                if (m_Game.m_Minute >=1)
                {
                    
                    SpawnEnemy(m_SpawnList.EnemyList[(int)EnnemyType.Goblin], m_RandomSpawningPoint, m_NumberOfEnemyToSpawn * m_DifficultyMultipliyer);
                    SpawnEnemy(m_SpawnList.EnemyList[(int)EnnemyType.Bat], m_RandomSpawningPoint, m_NumberOfEnemyToSpawn);
                    m_Elasped = 0;
                }
                if(m_Game.m_Second >= 30)
                {
                    SpawnEnemy(m_SpawnList.EnemyList[(int)EnnemyType.Goblin], m_RandomSpawningPoint, m_NumberOfEnemyToSpawn + 1);
                    SpawnEnemy(m_SpawnList.EnemyList[(int)EnnemyType.Bat], m_RandomSpawningPoint, m_NumberOfEnemyToSpawn/2);
                    m_Elasped = 0;
                }
                else
                {
                    SpawnEnemy(m_SpawnList.EnemyList[(int)EnnemyType.Goblin], m_RandomSpawningPoint, m_NumberOfEnemyToSpawn);
                    m_Elasped = 0;
                }
            }
        }
        if (m_SpawnerIsActive && !m_Game.m_IsPause && SceneManager.GetActiveScene().name == "Level01")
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
                if (m_Game.m_Minute >= 3)
                {
                    SpawnEnemy(m_SpawnList.EnemyList[(int)EnnemyType.Goblin], m_RandomSpawningPoint, m_NumberOfEnemyToSpawn * 2);
                    SpawnEnemy(m_SpawnList.EnemyList[(int)EnnemyType.Bat], m_RandomSpawningPoint, m_NumberOfEnemyToSpawn * 2);
                    SpawnEnemy(m_SpawnList.EnemyList[(int)EnnemyType.Mushroom], m_RandomSpawningPoint, m_NumberOfEnemyToSpawn);
                    
                    m_Elasped = 0;
                }
                if (m_Game.m_Minute >= 2)
                {
                    SpawnEnemy(m_SpawnList.EnemyList[(int)EnnemyType.Goblin], m_RandomSpawningPoint, m_NumberOfEnemyToSpawn * 2);
                    SpawnEnemy(m_SpawnList.EnemyList[(int)EnnemyType.Bat], m_RandomSpawningPoint, m_NumberOfEnemyToSpawn);
                    SpawnEnemy(m_SpawnList.EnemyList[(int)EnnemyType.Mushroom], m_RandomSpawningPoint, m_NumberOfEnemyToSpawn - 1);
                    m_SpawningCooldown = 20f;
                    m_Elasped = 0;
                }
                if (m_Game.m_Minute >= 1)
                {
                    SpawnEnemy(m_SpawnList.EnemyList[(int)EnnemyType.Goblin], m_RandomSpawningPoint, m_NumberOfEnemyToSpawn + 2);
                    SpawnEnemy(m_SpawnList.EnemyList[(int)EnnemyType.Bat], m_RandomSpawningPoint, m_NumberOfEnemyToSpawn);
                    m_Elasped = 0;

                }
                if (m_Game.m_Minute <= 0)
                {
                    SpawnEnemy(m_SpawnList.EnemyList[(int)EnnemyType.Goblin], m_RandomSpawningPoint, m_NumberOfEnemyToSpawn);
                    m_Elasped = 0;
                }
            }


        }


    }



    public void SpawnEnemy(GameObject enemy, Vector2 position, int numberToSpawn)
    {
        Vector2 offset = new Vector2(1, 1);
        for (int i = 0; i < numberToSpawn; i++)
        {
            GameObject newEnemy = Instantiate(enemy, position + offset, Quaternion.identity);
            newEnemy.GetComponent<EnemyBehavior>().SetGameManager(m_Game);
           // newEnemy.GetComponent<EnemyBehavior>().Init(PlayerAttack)
            //newEnemy.GetComponent<EnemyBehavior>().SetPlayerRef(m_Player);
            offset += new Vector2(1, 0);
        }

    }

    public void SpawnGoblin()
    {
        GameObject newEnemy = Instantiate(m_SpawnList.EnemyList[(int)EnnemyType.Goblin], m_Player.transform.position, Quaternion.identity);
    }
    public void SpawnBat()
    {
        GameObject newEnemy = Instantiate(m_SpawnList.EnemyList[(int)EnnemyType.Bat], m_Player.transform.position, Quaternion.identity);
    }

}
