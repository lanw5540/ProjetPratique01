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

    private bool m_IsMoving = false;
    private bool m_IsAttacking = false;

    private PlayerBehavior m_Player;
    protected void Awake()
    {
        m_CurrentHealth = m_Health;
        m_MovementSpeed = 1.75f;
        m_Player = FindFirstObjectByType<PlayerBehavior>();
    }
    protected void Update()
    {
        
        Movement(m_IsMoving);
        if (m_CurrentHealth <= 0f)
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

    public virtual void Movement(bool isMoving)
    {
        if (isMoving)
        {
            Vector2 moveDirection = (m_Player.transform.position - gameObject.transform.position).normalized;

            gameObject.GetComponent<Rigidbody2D>().linearVelocity = moveDirection * m_MovementSpeed;

        }

    }



}

