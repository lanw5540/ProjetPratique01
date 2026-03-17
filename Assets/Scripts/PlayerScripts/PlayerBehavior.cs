using System.Collections;
using UnityEngine;

public class PlayerBehavior : MonoBehaviour, IBaseStats
{
    public float m_Health { get; set; }
    public float m_CurrentHealth { get; set; }
    public float m_MovementSpeed { get; set; }
    public float m_AttackPower { get; set; } = 1f;
    public float m_AttackSpeed { get; set; }
    public bool m_IsAlive { get; set; }

    public int m_PlayerLevel { get; private set; } = 1;
    public int m_PlayerXP {get ;private set; } = 0;

    public int m_XpForNextLevel { get; private set; } = 4;

    public bool m_GainLevelWasCalled = false;
    private void Awake()
    {
        m_Health = 15f;
        m_CurrentHealth = m_Health;
    }
    private void Update()
    {
        //m_GainLevelWasCalled = 
        GainLevel();
    }
    public void DoDamage(float damageAmount)
    {
       
    }

    public void ReduceLife(float reduceAmount)
    {
        m_CurrentHealth -= reduceAmount;
    }
    public void GainHealth()
    {
        m_Health++;
    }
    public void GainPower()
    {
        m_AttackPower++;
    }
    public bool GainLevel()
    {
        if(m_PlayerXP>= m_XpForNextLevel)
        {
            //m_GainLevelWasCalled = true;
            m_PlayerLevel++;
            m_XpForNextLevel += m_XpForNextLevel;
            m_PlayerXP = 0;
            Debug.Log("Le hero monte de level");
            Debug.Log("prochain niveau:");
            Debug.Log(m_XpForNextLevel);
            Time.timeScale = 0;
            return true;
        }
        return false;
    }
    public void ReceiveXP(int xpAmount)
    {
        m_PlayerXP += xpAmount;
    }

    
}
