using System.Collections;
using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Drawing;
using UnityEngine;
using UnityEngine.Rendering;

public class EnemyBehavior : MonoBehaviour, IBaseStats
{
   
    public float m_Health { get; set; }
    public float m_CurrentHealth { get; set; } 
    public float m_MovementSpeed { get; set; }
    public float m_AttackPower { get; set; }
    public float m_AttackSpeed { get; set; }
    public bool m_IsAlive { get; set; }

    protected void Awake()
    {
        m_CurrentHealth = m_Health;
    }
    protected void Update()
    {
        if(m_CurrentHealth <= 0f)
        {
            Death();
        }
    }
   
    public void DoDamage(float damageAmount) 
    {
    
    }

    public virtual void Death()
    {
        Destroy(gameObject);
        Debug.Log("Death est appeler");
    }
    public virtual void ReduceLife(float reduceAmount) 
    {
        m_CurrentHealth -= reduceAmount;
        Debug.Log(m_CurrentHealth);
    }

    

    
}

