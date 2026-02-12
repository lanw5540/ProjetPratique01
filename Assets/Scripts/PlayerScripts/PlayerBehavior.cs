using UnityEngine;

public class PlayerBehavior : MonoBehaviour, IBaseStats
{
    public float m_Health {get;set;}
    public float m_CurrentHealth { get; set; }
    public float m_MovementSpeed { get; set; }
    public float m_AttackPower { get; set; } = 1f;
    public float m_AttackSpeed { get; set; }
    public bool m_IsAlive { get; set; }

    private int m_PlayerLevel = 1;
    private int m_PlayerXP=0;
    private int m_XpForNextLevel = 4;
    private void Awake()
    {
        m_Health = 15f;
    }
    private void Update()
    {
        GainLevel();
    }
    public void DoDamage(float damageAmount)
    {
       
    }

    public void ReduceLife(float reduceAmount)
    {
       
    }
    private void GainLevel()
    {
        if(m_PlayerXP>= m_XpForNextLevel)
        {
            m_PlayerLevel++;
            m_XpForNextLevel += m_XpForNextLevel;
            Debug.Log("Le hero monte de level");
            Debug.Log("prochain niveau:");
            Debug.Log(m_XpForNextLevel);
        }
    }
    public void ReceiveXP(int xpAmount)
    {
        m_PlayerXP += xpAmount;
    }
}
