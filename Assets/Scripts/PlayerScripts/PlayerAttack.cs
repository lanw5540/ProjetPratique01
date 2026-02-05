using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private bool m_IsAttacking;
    [SerializeField] private Collider2D m_AttackCollider;
    private float m_Elasped;
    private float m_AttackDuration = 0.5f;
    private Coroutine m_Coroutine;
    private void FixedUpdate()
    {
        if (m_IsAttacking)
        {
            m_Elasped += Time.deltaTime;
            if (m_Elasped >= m_AttackDuration)
            {
                m_IsAttacking = false;
                m_AttackCollider.enabled = false;
                m_Elasped = 0f;
            }
        }
    }
    public void OnAttack(float damage)
    {
        if (!m_IsAttacking)
        {
            m_IsAttacking = true;
            m_AttackCollider.enabled = true;

        }
    }

    public bool GetIsAttacking()
    {
        return m_IsAttacking;
    }
    
    
   
}
