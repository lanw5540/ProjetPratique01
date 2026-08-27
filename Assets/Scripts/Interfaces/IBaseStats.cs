using UnityEngine;

public interface IBaseStats 
{
    
    float m_Health { get; set; }
    float m_CurrentHealth { get; set; }
    float m_MovementSpeed { get; set; }
    float m_AttackPower { get; set; }
    float m_AttackSpeed { get; set; }
    bool m_IsAlive { get; set; }

    void DoDamage(float damageAmount);
    void ReduceLife(int reduceAmount);
}
