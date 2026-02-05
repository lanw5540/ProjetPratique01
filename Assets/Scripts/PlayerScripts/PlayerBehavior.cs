using UnityEngine;

public class PlayerBehavior : MonoBehaviour, IBaseStats
{
    public float m_Health {get;set;}
    public float m_CurrentHealth { get; set; }
    public float m_MovementSpeed { get; set; }
    public float m_AttackPower { get; set; } = 1f;
    public float m_AttackSpeed { get; set; }
    public bool m_IsAlive { get; set; }

    public void DoDamage(float damageAmount)
    {
       
    }

    public void ReduceLife(float reduceAmount)
    {
       
    }
}
